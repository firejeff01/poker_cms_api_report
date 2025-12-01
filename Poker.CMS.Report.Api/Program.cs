using Autofac;
using Autofac.Extensions.DependencyInjection;
using Hangfire;
using Hangfire.Mongo;
using Hangfire.Mongo.Migration.Strategies;
using Hangfire.Mongo.Migration.Strategies.Backup;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http.Timeouts;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.OpenApi.Models;
using MongoDB.Driver;
using NLog;
using NLog.Web;
using OfficeOpenXml;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Common.Helpers;
using Poker.CMS.Common.Helpers.CardHand;
using Poker.CMS.Common.Helpers.CardHand.Interfaces;
using Poker.CMS.Common.Helpers.Interface;
using Poker.CMS.Common.Interface;
using Poker.CMS.Common.Json;
using Poker.CMS.Common.Localization;
using Poker.CMS.Common.Logging;
using Poker.CMS.Common.Middlewares;
using Poker.CMS.Common.OperationLog;
using Poker.CMS.Common.Repository;
using Poker.CMS.Common.Startup.Extension;
using Poker.CMS.Common.Startup.Interface;
using Poker.CMS.Common.Startup.Service;
using Poker.CMS.Report.Api.Exceptions;
using Poker.CMS.Report.Api.Filters;
using Poker.CMS.Report.Api.Middlewares;
using Poker.CMS.Report.Api.Services;
using Poker.CMS.Report.Api.Services.Infrastructure;
using Poker.CMS.Report.Api.Services.Interface;
using Poker.CMS.Report.Api.Startup;
using Poker.CMS.Report.Domain.Helpers;
using Poker.CMS.Report.Domain.Helpers.Interface;
using Poker.CMS.Report.Domain.Services.Migrate;
using Poker.CMS.Report.Domain.Services.Migrate.Interface;
using Poker.CMS.Report.Domain.Services.Report;
using Poker.CMS.Report.Domain.Services.Report.Interface;
using Poker.CMS.Report.Domain.Services.ReportFactory;
using Poker.CMS.Report.Domain.Services.ReportFactory.Interface;
using Poker.CMS.Report.Domain.Services.ReportFilter;
using Poker.CMS.Report.Domain.Services.ReportFilter.Interface;
using Poker.CMS.Report.Infrastructure;
using Poker.CMS.Report.Infrastructure.IndexDefinitions.Report.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.MongoDB;
using Poker.CMS.Report.Shared.Settings;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Reflection;
using AgentProfitDTO = Poker.CMS.Report.Domain.DTOs.AgentProfit;
using DomainFilterDTO = Poker.CMS.Report.Domain.DTOs;
using Entity = Poker.CMS.Report.Infrastructure.Entities;
using EVCashoutLogDTO = Poker.CMS.Report.Domain.DTOs.EVCashoutLog;
using HostProfitLogDTO = Poker.CMS.Report.Domain.DTOs.HostProfitLog;
using IExceptionHandler = Poker.CMS.Report.Api.Exceptions.Interface.IExceptionHandler;
using PlayerGameLogDTO = Poker.CMS.Report.Domain.DTOs.PlayerGameLog;
using PlayerTrandeLogDTO = Poker.CMS.Report.Domain.DTOs.PlayerTradeLog;
using ProfitDTO = Poker.CMS.Report.Domain.DTOs.Profit;
using ShopDTO = Poker.CMS.Report.Domain.DTOs.Shop;
using EvCashDTO = Poker.CMS.Report.Domain.DTOs.EvCash;
using ProfitLogDTO = Poker.CMS.Report.Domain.DTOs.ProfitLog;
using Report = Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using RoundSeatLogDTO = Poker.CMS.Report.Domain.DTOs.RoundSeatLog;
using StoreTradeLogDTO = Poker.CMS.Report.Domain.DTOs.StoreTradeLog;
using TableProfitLogDTO = Poker.CMS.Report.Domain.DTOs.TableProfitLog;

var logger = NLog.LogManager.Setup().LoadConfigurationFromAppSettings().GetCurrentClassLogger();
logger.Debug("init main");

try
{
    var builder = WebApplication.CreateBuilder(args);

    // Configure services
    ConfigureServices(builder);

    var app = builder.Build();

    // Configure middleware pipeline
    Configure(app, builder.Environment);

    // 建立 MongoClient 和初始化 index
    await InitializeMongoIndexesAsync(app.Services);

    app.Run();
}
catch (Exception exception)
{
    // Capture startup exceptions and log them
    logger.Error(exception, "Stopped program because of exception");
    throw;
}
finally
{
    // Ensure NLog is properly shut down
    NLog.LogManager.Shutdown();
}

void ConfigureServices(WebApplicationBuilder builder)
{
    // 👇 新增 Kestrel Timeout 設定，延長 KeepAlive 與 Headers Timeout（預設是 2 分鐘 & 30 秒）
    builder.WebHost.ConfigureKestrel(options =>
    {
        options.Limits.KeepAliveTimeout = TimeSpan.FromMinutes(10);// 原本預設 2 分鐘
        options.Limits.RequestHeadersTimeout = TimeSpan.FromMinutes(10);// 原本預設 30 秒
    });

    var environmentName = builder.Environment.EnvironmentName;
    builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
      .AddJsonFile($"appsettings.{environmentName}.json", optional: true, reloadOnChange: true);

    if (builder.Environment.IsDevelopment())
    {
        builder.Services.AddRazorPages();
    }

    // 持久化 Data Protection Key 到文件夾
    builder.Services.AddDataProtection()
        .PersistKeysToFileSystem(new DirectoryInfo(@"/app/data-protection-keys"))
        .SetApplicationName("Poker.CMS.Report.Api");

    builder.Services.AddScoped<IExceptionHandler, ExceptionHandler>();
    builder.Services.AddScoped(typeof(ILinqListHelper<,>), typeof(LinqListHelper<,>));
    builder.Services.AddScoped(typeof(IExcelService<,>), typeof(ExcelService<,>));
    builder.Services.AddScoped(typeof(ICsvService<>), typeof(CsvService<>));
    builder.Services.AddScoped(typeof(IFilterFactory<,>), typeof(FilterFactory<,>));

    #region IMigrateProcessorEndTime

    builder.Services.AddScoped(typeof(IMigrateProcessorEndTime<>), typeof(MigrateProcessorEndTime<>));
    builder.Services.AddScoped<IMigrateDataProviderEndTime<Report.AgentOnlineLog>, MigrateAgentOnlineLogService>();
    builder.Services.AddScoped<IMigrateDataProviderEndTime<Report.OnlineLog>, MigrateOnlineLogService>();
    builder.Services.AddScoped<IMigrateDataProviderEndTime<Report.EVCashoutLog>, MigrateEVCashoutLogOldService>();
    builder.Services.AddScoped<IMigrateDataProviderEndTime<Report.HostProfitLog>, MigrateHostProfitLogService>();
    builder.Services.AddScoped<IMigrateDataProviderEndTime<Report.StoreTradeLog>, MigrateShopEarningsOldService>();
    builder.Services.AddScoped<IMigrateDataProviderEndTime<Report.RoundProfitLog>, MigrateRoundProfitLogService>();
    builder.Services.AddScoped<IMigrateDataProviderEndTime<Report.RoundSeatLog>, MigrateRoundSeatLogService>();
    builder.Services.AddScoped<IMigrateDataProviderEndTime<Report.GoldLog>, MigrateGoldLogService>();
    builder.Services.AddScoped<IMigrateDataProviderEndTime<Report.RoundLog>, MigrateDataProviderDefault<Poker.CMS.Report.Infrastructure.Entities.Texas.RoundLog, Report.RoundLog>>();
    builder.Services.AddScoped<IMigrateDataProviderEndTime<Report.DepositLog>, MigrateDepositLogService>();
    builder.Services.AddScoped<IMigrateDataProviderEndTime<Report.AgentTransfer>, MigrateAgentTransferService>();
    builder.Services.AddScoped<IMigrateDataProviderEndTime<Report.ProfitLog>, MigrateProfitLogFromGoldLogService>();
    builder.Services.AddScoped<IMigrateDataProviderEndTime<Report.ProfitLog>, MigrateProfitLogFromShopEarningsService>();
    builder.Services.AddScoped<IMigrateDataProviderEndTime<Report.AgentProfit>, MigrateAgentProfitService>();
    builder.Services.AddScoped<IMigrateDataProviderEndTime<Report.EvEarning>, MigrateEVEarningsService>();
    builder.Services.AddScoped<IMigrateDataProviderEndTime<Report.ShopEarning>, MigrateShopEarningsService>();

    #endregion IMigrateProcessorEndTime

    builder.Services.AddScoped(typeof(IMongoQueryHelper<>), typeof(MongoQueryHelper<>));

    builder.Services.AddSingleton(typeof(ICacheHelper), typeof(CacheHelper));
    builder.Services.Configure<AppSettings>(builder.Configuration);
    builder.Services.Configure<ConnectionStrings>(builder.Configuration.GetSection("ConnectionStrings"));
    builder.Services.Configure<ExcelSettings>(builder.Configuration.GetSection("ExcelSettings"));


    #region ReportService

    builder.Services.AddScoped<IReportFactory<Entity.MongoDB.AgentProfitOld, AgentProfitDTO.Filter, AgentProfitDTO.SummaryData>, AgentProfitService>();
    builder.Services.AddScoped<IReportFactory<Entity.MongoDB.RoundSeatLog, RoundSeatLogDTO.Filter, RoundSeatLogDTO.SummaryData>, RoundSeatLogService>();
    builder.Services.AddScoped<IReportFactory<Entity.MongoDB.AgentTransfer, Poker.CMS.Report.Domain.DTOs.PlayerTransfer.Filter, Poker.CMS.Report.Domain.DTOs.PlayerTransfer.SummaryData>, PlayerTransferService>();
    builder.Services.AddScoped<IReportFactory<Entity.MongoDB.PlayerGameLog, PlayerGameLogDTO.Filter, RoundSeatLogDTO.SummaryData>, PlayerGameLogService>();
    builder.Services.AddScoped<IReportFactory<Entity.MongoDB.ProfitLog, ProfitLogDTO.Filter, ProfitLogDTO.SummaryData>, ProfitLogService>();
    builder.Services.AddScoped<IReportFactory<Entity.MongoDB.EVCashoutLog, EVCashoutLogDTO.Filter, EVCashoutLogDTO.SummaryData>, EVCashoutLogService>();
    builder.Services.AddScoped<IReportFactory<Entity.MongoDB.HostProfitLog, HostProfitLogDTO.Filter, HostProfitLogDTO.SummaryData>, HostProfitLogService>();
    builder.Services.AddScoped<IReportFactory<Entity.MongoDB.StoreTradeLog, StoreTradeLogDTO.Filter, StoreTradeLogDTO.SummaryData>, StoreTradeLogService>();
    builder.Services.AddScoped<IReportFactory<Entity.MongoDB.TableProfitLog, TableProfitLogDTO.Filter, TableProfitLogDTO.SummaryData>, TableProfitLogService>();
    // CupAgentProfit registrations
    builder.Services.AddScoped<IReportFactory<Report.CupAgentProfit, Poker.CMS.Report.Domain.DTOs.CupAgentProfit.Filter, Poker.CMS.Report.Domain.DTOs.CupAgentProfit.SummaryData>, CupAgentProfitService>();
    builder.Services.AddScoped<IFilterDefinitionFactory<Report.CupAgentProfit, Poker.CMS.Report.Domain.DTOs.CupAgentProfit.Filter>, CupAgentProfitService>();
    builder.Services.AddScoped<IFilterDefinitionFactory<Entity.MongoDB.GoldLog, PlayerTrandeLogDTO.Filter>, PlayerTradeLogService>();
    builder.Services.AddScoped<IFilterDefinitionFactory<Entity.MongoDB.AgentProfit, ProfitDTO.Filter>, ProfitService>();
    builder.Services.AddScoped<IFilterDefinitionFactory<Entity.MongoDB.ShopEarning, ShopDTO.Filter>, ShopService>();
    builder.Services.AddScoped<IFilterDefinitionFactory<Entity.MongoDB.EvEarning, EvCashDTO.Filter>, EvCashService>();

    builder.Services.AddScoped(typeof(IReportService<,,,>), typeof(ReportService<,,,>));
    builder.Services.AddScoped(typeof(IReportListService<,>), typeof(ReportListService<,>));

    builder.Services.AddOperationLogging();

    builder.Services
    .AddScoped<IOperationLogRepository, OperationLogRepository>();

    #endregion ReportService

    builder.Services.AddScoped(typeof(IMongoListHelper<,>), typeof(MongoListHelper<,>));
    builder.Services.AddScoped<IReportFilterDefinition<OperationLog, DomainFilterDTO.OperationLog.Filter>, OperationLogReportFilter>();

    // Register services and repositories by scanning the assembly
    var assemblies = new[]
    {
        Assembly.Load("Poker.CMS.Report.Api"),
        Assembly.Load("Poker.CMS.Report.Domain"),
        Assembly.Load("Poker.CMS.Report.Infrastructure"),
    };

    builder.Services.Scan(scan => scan
        .FromAssemblies(assemblies)
        .AddClasses(classes => classes.Where(type =>
            type.Name.EndsWith("Service") ||
            type.Name.EndsWith("Repository") ||
            type.Name.EndsWith("Index")))
        .AsImplementedInterfaces()
        .WithScopedLifetime());

    // 設置 Autofac 作為 DI 容器
    builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
    builder.Host.ConfigureContainer<ContainerBuilder>(containerBuilder =>
    {
        AutofacConfig.ConfigureContainer(containerBuilder, builder.Services);
    });

    // 註冊日誌系統
    builder.Services.AddLogging();
    builder.Services.AddMemoryCache();
    builder.Services.AddSingleton<CacheService>();

    #region hangfire

    var settings = builder.Configuration.Get<AppSettings>();
    if (settings.Hangfire.StartServer)
    {
        var migrationOptions = new MongoMigrationOptions
        {
            MigrationStrategy = new DropMongoMigrationStrategy(),
            BackupStrategy = new CollectionMongoBackupStrategy()
        };

        // Configure Hangfire to use MongoDB with migration options
        builder.Services.AddHangfire(config =>
        {
            config.SetDataCompatibilityLevel(CompatibilityLevel.Version_170);
            config.UseSimpleAssemblyNameTypeSerializer();
            config.UseRecommendedSerializerSettings();
            config.UseMongoStorage(settings.ConnectionStrings.MongoDB.PokerCMSHangfire, new MongoStorageOptions
            {
                MigrationOptions = migrationOptions,
                CheckConnection = false,
                CheckQueuedJobsStrategy = CheckQueuedJobsStrategy.Poll,
                Prefix = "Report"
            });
            config.UseFilter(new AutomaticRetryAttribute { Attempts = 0 });
        });

        builder.Services.AddHangfireServer(options =>
        {
            options.Queues = new[] { "default", "migrate" };
        });
    }

    #endregion hangfire

    // 設定 api timeout 時間
    builder.Services.AddRequestTimeouts(options =>
    {
        options.DefaultPolicy = new RequestTimeoutPolicy { Timeout = TimeSpan.FromSeconds(600)};
    });

    builder.Services.AddScoped<ModulePermissionFilter>();

    builder.Services
    .AddControllers()
    .AddJsonOptions(opts =>
    {
        // 全域生效
        opts.JsonSerializerOptions.PropertyNamingPolicy = new SnakeCaseNamingPolicy();
        opts.JsonSerializerOptions.DictionaryKeyPolicy = new SnakeCaseNamingPolicy();
    });
    builder.Services.AddHttpContextAccessor();
    builder.Services.AddScoped<IRequestContext, RequestContext>();

    // Configure NLog as the logging provider
    builder.Logging.ClearProviders();
    builder.Logging.SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Information);
    builder.Host.UseNLog();

    // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
    builder.Services.AddEndpointsApiExplorer();

    builder.Services.AddSwaggerGen(options =>
    {
        options.CustomSchemaIds(type =>
        {
            // 取得完整類別名稱（包含 Namespace）
            var fullName = type.FullName; // 例如 Poker.CMS.Main.Api.Models.Api.Request.PermissionSetting.AddRequest

            // 找到第 6 個 '.' 的位置
            var parts = fullName.Split('.');
            if (parts.Length > 6)
            {
                return string.Join(".", parts.Skip(6)); // 只保留第 6 個 '.' 之後的部分
            }

            return type.Name; // 若不足 6 個 '.'，則回傳原始類別名稱
        });

        options.SwaggerDoc("report", new OpenApiInfo { Title = "Report", Version = "v1" });
        options.SwaggerDoc("job", new OpenApiInfo { Title = "Job", Version = "v1" });
        options.SwaggerDoc("internal", new OpenApiInfo { Title = "Internal", Version = "v1" });
        options.SwaggerDoc("agentv1", new OpenApiInfo
        {
            Title = "Agent API",
            Version = "v1",
            Description = "API for agent users"
        });

        options.SwaggerDoc("agentv2", new OpenApiInfo
        {
            Title = "Agent API v2",
            Version = "v2",
            Description = "API for agent users"
        });

        options.SwaggerDoc("test", new OpenApiInfo { Title = "Test", Version = "v1" });

        // Add the security definition
        options
        .AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            In = ParameterLocation.Header,
            Description = "輸入 'Bearer' 空一格再輸入 token",
            Name = "Authorization",
            Type = SecuritySchemeType.ApiKey,
            Scheme = "Bearer"
        });

        options.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });

        // Apply the security requirement conditionally
        options.OperationFilter<AuthorizeCheckOperationFilter>();

        // 根據 ApiExplorerSettings 屬性自動分組
        options.DocInclusionPredicate((docName, apiDesc) =>
        {
            if (!apiDesc.TryGetMethodInfo(out MethodInfo methodInfo)) return false;

            var groupName = methodInfo.DeclaringType
                .GetCustomAttributes(true)
                .OfType<ApiExplorerSettingsAttribute>()
                .Select(attr => attr.GroupName)
                .FirstOrDefault() ?? string.Empty;

            return groupName == docName;
        });

        // using System.Reflection;
        var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
        options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
        options.EnableAnnotations();
    });

    #region JWT 注入

    builder.Services.AddJwtAuthentication(builder.Configuration);
    builder.Services.AddAuthorization();

    #endregion JWT 注入

    // Add services to the container.
    builder.Services.AddRazorPages()
            .AddViewLocalization() //配置多國語系
            .AddDataAnnotationsLocalization();

    // DI Localization
    builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
    builder.Services.AddSingleton<IStringLocalizerFactory, JsonStringLocalizerFactory>();
    builder.Services.AddSingleton<IStringLocalizer, JsonStringLocalizer>();

    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    builder.Services.AddSingleton<CultureService>();
    builder.Services.AddTransient<LoggingHandler>();
    builder.Services.AddHttpClient("LogHttpClient")
    .AddHttpMessageHandler<LoggingHandler>();

    // 註冊啟動後執行的工作(設定排程)
    builder.Services.AddHostedService<StartupService>();

    #region 註冊服務啟動健康檢查與通知功能

    builder.Services.AddStartupHealthCheck();
    builder.Services.AddSingleton<IDatabaseHealthChecker, MongoHealthChecker>();
    builder.Services.AddSingleton<IDatabaseHealthChecker, MySqlHealthChecker>();
    // 把 AssistantApiRepository 註冊為 INotifier
    builder.Services.AddSingleton<INotifier, AssistantApiRepository>();

    // 為 AssistantApiRepository 註冊一支名為 "LogHttpClient" 的 HttpClient，並設定 BaseAddress 為 settings.Urls.Assistant
    builder.Services.AddHttpClient<AssistantApiRepository>("LogHttpClient", (sp, client) =>
    {
        client.BaseAddress = new Uri(settings.Urls.Assistant);
    });

    builder.Services.AddSingleton<ICardHandClassifier, CardHandClassifier>();
    #endregion 註冊服務啟動健康檢查與通知功能
}

void Configure(WebApplication app, IWebHostEnvironment env)
{
    // 設定 ForwardedHeadersMiddleware
    var forwardedHeadersOptions = new ForwardedHeadersOptions
    {
        ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
    };

    // 允許所有 proxy 轉發 IP (X-Forwarded-For)
    forwardedHeadersOptions.KnownProxies.Clear();
    forwardedHeadersOptions.KnownNetworks.Clear();

    app.UseForwardedHeaders(forwardedHeadersOptions);
    app.UseRouting();
    app.UseAuthentication();
    app.UseAuthorization();

    // 只保留 questStringCultureProvider
    app.UseRequestLocalization(options =>
    {
        options.DefaultRequestCulture = new RequestCulture("zh-TW");
        var questStringCultureProvider = options.RequestCultureProviders[0];
        options.RequestCultureProviders.RemoveAt(0);
        options.RequestCultureProviders.RemoveAt(0);
        options.RequestCultureProviders.RemoveAt(0);
        options.RequestCultureProviders.Insert(0, questStringCultureProvider);
    });

    // Register middlewares
    app.UseRequestLogging();
    app.UseMiddleware<CurrentUserMiddleware>();
    app.UseMiddleware<CultureMiddleware>();
    app.UseMiddleware<ApiKeyMiddleware>();
    app.UseMiddleware<RequestTimeoutMiddleware>(TimeSpan.FromSeconds(600));// 10 mins

    app.UseOperationLogging();

    app.UseMiddleware<ExceptionHandlingMiddleware>();

    var settings = app.Configuration.Get<AppSettings>();

    if (settings?.Hangfire.StartServer == true)
    {
        // 使用 Hangfire 儀表板
        app.UseHangfireDashboard("/hangfire", new DashboardOptions
        {
            Authorization = new[]
        {
            new HangfireDashboardAuthFilter(new BasicAuthAuthorizationFilterOptions
            {
                RequireSsl = false,
                SslRedirect = false,
                LoginCaseSensitive = true,
                Users = new[]
                {
                    new BasicAuthAuthorizationUser
                    {
                        Login = settings.Hangfire.Account,
                        PasswordClear = settings.Hangfire.Password,
                    }
                }
            })
        }
        });

        app.MapHangfireDashboard();

        // Hangfiere 例外處理
        var exceptionHandler = app.Services.GetRequiredService<IExceptionHandler>();
        var logger = app.Services.GetRequiredService<ILogger<JobExceptionHandlingFilter>>();
        GlobalJobFilters.Filters.Add(new JobExceptionHandlingFilter(exceptionHandler, logger));
    }

    if (settings?.IsDevelopment == true)
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/report/swagger.json", "Report");
            c.SwaggerEndpoint("/swagger/job/swagger.json", "Job");
            c.SwaggerEndpoint("/swagger/internal/swagger.json", "Internal");
            c.SwaggerEndpoint("/swagger/agentv1/swagger.json", "Agent v1 (game server access only)");
            c.SwaggerEndpoint("/swagger/agentv2/swagger.json", "Agent v2 (game server access only)");
            c.RoutePrefix = "swagger";
        });
    }

    app.UseHttpsRedirection();

    // 取得當前版本
    app.MapGet("/version", () =>
    {
        var version = Assembly
            .GetExecutingAssembly()
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
            .InformationalVersion;

        return Results.Ok(new { version });
    });

    app.MapControllers();

#if DEBUG
    app.UseDeveloperExceptionPage();
#endif

    // enable CORS
    //if (settings?.IsDevelopment == true)
    //{
    //    app.UseCors(builder =>
    //    builder.AllowAnyOrigin()
    //           .AllowAnyMethod()
    //           .AllowAnyHeader());
    //}
    //else
    //{
    //    // Apply the CORS policy globally
    //    app.UseCors("AllowSpecificOrigin");
    //}

    // dapper model mapper 設定
    Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
}

async Task InitializeMongoIndexesAsync(IServiceProvider services)
{
    using var scope = services.CreateScope();
    var serviceProvider = scope.ServiceProvider;

    var indexDefinitions = serviceProvider.GetServices<IMongoIndexDefinition>();
    var notifier = serviceProvider.GetRequiredService<INotifier>();
    var indexManager = new MongoIndexManager(indexDefinitions, notifier);

    await indexManager.EnsureAllIndexesAsync();
}