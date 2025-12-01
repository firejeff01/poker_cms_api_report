using Poker.CMS.Report.Infrastructure.Entities.TexasSys;

namespace Poker.CMS.Report.Infrastructure.Repositories.TexasSys.Interface
{
    public interface IGameRepository
    {
        IEnumerable<Game> GetList();
    }
}