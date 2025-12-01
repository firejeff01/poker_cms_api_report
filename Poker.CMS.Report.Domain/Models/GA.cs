namespace Poker.CMS.Report.Domain.Models
{
    /// <summary>
    /// 總代理商
    /// </summary>
    public class GA
    {
        public GA(int id, string name, string companyName)
        {
            Id = id;
            Name = name;
            CompanyName = companyName;
        }

        public int Id { get; set; }

        public string Name { get; set; }

        public string CompanyName { get; set; }
    }
}