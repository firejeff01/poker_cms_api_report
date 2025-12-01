namespace Poker.CMS.Report.Shared.Settings
{
    public class JwtSettings
    {
        public string Issuer { get; set; }

        public string SignKey { get; set; }

        public int ExpirationInDays { get; set; }

    }
}
