using Poker.CMS.Report.Infrastructure.Entities.Texas;

namespace Poker.CMS.Report.Infrastructure.Repositories.Texas.Interface
{
    public interface ITableRuleRepository
    {
        IEnumerable<TableRule> GetList();
    }
}
