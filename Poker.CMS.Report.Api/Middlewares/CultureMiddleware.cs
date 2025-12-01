using Poker.CMS.Common.Extensions;
using Poker.CMS.Common.Helpers;
using Poker.CMS.Report.Domain.DTOs;
using Poker.CMS.Report.Domain.Services.Interface;

namespace Poker.CMS.Report.Api.Middlewares
{
    public class CultureMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly string defaultCulture = "zh-TW";
        private List<CultureInfo> SupportedCultures { get; set; }
        private readonly ILogger<CultureMiddleware> _logger;

        public CultureMiddleware(RequestDelegate next, IConfiguration configuration, ILogger<CultureMiddleware> logger)
        {
            _next = next;
            SupportedCultures = configuration.GetSection("SupportedCultures").Get<List<CultureInfo>>();
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, ICurrentUserService userService)
        {
            string culture = defaultCulture;

            // 1. 先從 QueryString 取得語系參數
            var queryLang = context.Request.Query["lang"].ToString();
            if (!string.IsNullOrEmpty(queryLang))
            {
                culture = queryLang.Equals("en", StringComparison.OrdinalIgnoreCase) ? "en-US" : queryLang;
            }

            // 2. 如果使用者已登入則用使用者的語系
            var userId = context.User.Identity?.Name;
            if (!string.IsNullOrEmpty(userId))
            {
                var user = userService.User;
                if (user != null)
                {
                    culture = user.Language.GetCultureCode();
                }
            }

            // 3. 如果不支援的語系則使用預設語系
            if (!SupportedCultures.Any(x => x.Culture == culture))
            {
                _logger.LogError($"Unsupported culture: {culture}");
                culture = defaultCulture;
            }

            // 4. 設定文化資訊
            LanguageHelper.SetCultureInfo(culture);

            // 5. 傳遞到下一個中介層
            await _next(context);
        }
    }
}