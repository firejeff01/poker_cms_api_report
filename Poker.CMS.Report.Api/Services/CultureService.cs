using Poker.CMS.Report.Domain.DTOs;

namespace Poker.CMS.Report.Api.Services
{
    public class CultureService
    {
        public List<CultureInfo> SupportedCultures { get; set; }

        public CultureService(IConfiguration configuration)
        {
            SupportedCultures = configuration.GetSection("SupportedCultures").Get<List<CultureInfo>>();
        }
    }
}
