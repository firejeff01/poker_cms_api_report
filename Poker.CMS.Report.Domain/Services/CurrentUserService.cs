using Poker.CMS.Report.Domain.Models;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Api.Interface;
using System.Security.Claims;

namespace Poker.CMS.Report.Domain.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IUserApiRepository _userRepo;
        public User User { get; private set; }

        public CurrentUserService(IUserApiRepository userRepo)
        {
            _userRepo = userRepo;
            User = new User();  // 預設為空 user
        }

        public async Task InitializeAsync(ClaimsPrincipal principal)
        {
            User = await UserFactory.CreateFromClaimsAsync(principal, _userRepo);
        }

    }
}