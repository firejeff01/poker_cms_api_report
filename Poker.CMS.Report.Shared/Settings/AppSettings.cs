namespace Poker.CMS.Report.Shared.Settings
{
    public class AppSettings
    {
        public Urls Urls { get; set; } = new Urls();
        public bool IsDevelopment { get; set; }

        public List<string> IPWhiteList { get; set; }

        public Migration Migration { get; set; }

        public ConnectionStrings ConnectionStrings { get; set; }

        public ApiKeys ApiKeys { get; set; }

        public JwtSettings JwtSettings { get; set; }

        public Hangfire Hangfire { get; set; }
    }
}