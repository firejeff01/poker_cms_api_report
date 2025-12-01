using Poker.CMS.Report.Domain.Models;
using System.Security.Claims;

namespace Poker.CMS.Report.Domain.Services.Interface
{
    public interface ICurrentUserService
    {
        /// <summary>呼叫過後，.User 就會被填好</summary>
        Task InitializeAsync(ClaimsPrincipal principal);

        /// <summary>已登入時的 User 物件，若沒登入則是預設值</summary>
        User User { get; }
    }
}