using Autofac;
using AutoMapper;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Poker.CMS.Common.Helpers;
using Poker.CMS.Report.Api.MappingProfiles;
using Poker.CMS.Report.Domain.MappingProfiles;
using Poker.CMS.Report.Domain.Services.Migrate;
using Poker.CMS.Report.Domain.Services.Migrate.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Poker.CMS.Report.Shared.Settings;

namespace Poker.CMS.Report.Api.Startup
{
    /// <summary>
    /// Autofac configuration
    /// </summary>
    public static class AutofacConfig
    {
        /// <summary>
        /// Configure container
        /// </summary>
        /// <param name="containerBuilder"></param>
        /// <param name="services"></param>
        public static void ConfigureContainer(ContainerBuilder containerBuilder, IServiceCollection services)
        {
            containerBuilder.RegisterType<SnowflakeIdGenerator>().AsSelf().SingleInstance();

            containerBuilder.RegisterType<MigrateProfitLogFromGoldLogService>()
                            .As<IMigrateDataProviderEndTime<ProfitLog>>()
                            .Named<IMigrateDataProviderEndTime<ProfitLog>>("GoldLog");

            containerBuilder.RegisterType<MigrateProfitLogFromShopEarningsService>()
                            .As<IMigrateDataProviderEndTime<ProfitLog>>()
                            .Named<IMigrateDataProviderEndTime<ProfitLog>>("ShopEarnings");

            containerBuilder.Register(context =>
            {
                var logger = context.Resolve<ILogger<MigrateProcessorEndTime<ProfitLog>>>();
                var providerAgent = context.ResolveNamed<IMigrateDataProviderEndTime<ProfitLog>>("GoldLog");
                var mongoDb = context.Resolve<IMongoDbRepository>();
                var settings = context.Resolve<IOptions<AppSettings>>();
                return new MigrateProcessorEndTime<ProfitLog>(logger, providerAgent, mongoDb, settings);
            }).Named<IMigrateProcessorEndTime<ProfitLog>>("GoldLog");

            containerBuilder.Register(context =>
            {
                var logger = context.Resolve<ILogger<MigrateProcessorEndTime<ProfitLog>>>();
                var providerAgent = context.ResolveNamed<IMigrateDataProviderEndTime<ProfitLog>>("ShopEarnings");
                var mongoDb = context.Resolve<IMongoDbRepository>();
                var settings = context.Resolve<IOptions<AppSettings>>();
                return new MigrateProcessorEndTime<ProfitLog>(logger, providerAgent, mongoDb, settings);
            }).Named<IMigrateProcessorEndTime<ProfitLog>>("ShopEarnings");

            // Register two different IMigrateDataProvider instances with names
            containerBuilder.RegisterType<MigrateAgentEarningsService>()
                            .As<IMigrateDataProviderEndTime<AgentProfitOld>>()
                            .Named<IMigrateDataProviderEndTime<AgentProfitOld>>("agent");

            containerBuilder.RegisterType<MigrateEVEarningsOldService>()
                            .As<IMigrateDataProviderEndTime<AgentProfitOld>>()
                            .Named<IMigrateDataProviderEndTime<AgentProfitOld>>("ev");

            containerBuilder.Register(context =>
            {
                var logger = context.Resolve<ILogger<MigrateProcessorEndTime<AgentProfitOld>>>();
                var providerAgent = context.ResolveNamed<IMigrateDataProviderEndTime<AgentProfitOld>>("agent");
                var mongoDb = context.Resolve<IMongoDbRepository>();
                var settings = context.Resolve<IOptions<AppSettings>>();
                return new MigrateProcessorEndTime<AgentProfitOld>(logger, providerAgent, mongoDb, settings);
            }).Named<IMigrateProcessorEndTime<AgentProfitOld>>("agent");

            containerBuilder.Register(context =>
            {
                var logger = context.Resolve<ILogger<MigrateProcessorEndTime<AgentProfitOld>>>();
                var providerAgent = context.ResolveNamed<IMigrateDataProviderEndTime<AgentProfitOld>>("ev");
                var mongoDb = context.Resolve<IMongoDbRepository>();
                var settings = context.Resolve<IOptions<AppSettings>>();
                return new MigrateProcessorEndTime<AgentProfitOld>(logger, providerAgent, mongoDb, settings);
            }).Named<IMigrateProcessorEndTime<AgentProfitOld>>("ev");

            // Register MappingProfile
            containerBuilder.RegisterType<ApiMappingProfile>()
                .As<Profile>()
                .SingleInstance();

            containerBuilder.Register(c =>
            {
                var localizer = c.Resolve<IStringLocalizer>();
                return new ApiResponseMappingProfile(localizer);
            }).As<Profile>().SingleInstance();

            containerBuilder.Register(c =>
            {
                return new DomainModelMappingProfile();
            }).As<Profile>().SingleInstance();

            containerBuilder.Register(c =>
            {
                return new DbMappingProfile();
            }).As<Profile>().SingleInstance();

            containerBuilder.Register(c =>
            {
                return new DTOMappingProfile();
            }).As<Profile>().SingleInstance();

            containerBuilder.Register(context =>
            {
                var profiles = context.Resolve<IEnumerable<Profile>>(); // Resolves all registered profiles
                var configuration = new MapperConfiguration(cfg =>
                {
                    foreach (var profile in profiles)
                    {
                        cfg.AddProfile(profile);
                    }
                });
                return configuration.CreateMapper(); // Create IMapper instance
            }).As<IMapper>().SingleInstance(); // Register as Singleton

            containerBuilder.Register(c => new SnowflakeIdGenerator(1, 1))
               .AsSelf()
               .SingleInstance();
        }
    }
}