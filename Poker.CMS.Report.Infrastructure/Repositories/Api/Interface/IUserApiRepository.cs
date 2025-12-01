using Poker.CMS.Common.Api.Response.Internal;

namespace Poker.CMS.Report.Infrastructure.Repositories.Api.Interface
{
    public interface IUserApiRepository
    {
        Task<User> GetByIdAsync(int id);
    }
}