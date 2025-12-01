using Poker.CMS.Common.Enums;
using Poker.CMS.Domain.Constants;
using Poker.CMS.Report.Domain.Models;
using Poker.CMS.Report.Infrastructure.Repositories.Api.Interface;
using System.Security.Claims;

namespace Poker.CMS.Report.Domain.Services
{
    public static class UserFactory
    {
        public static async Task<User> CreateFromClaimsAsync(
            ClaimsPrincipal claimsPrincipal,
            IUserApiRepository userRepo)
        {
            // 未登入或無身份，直接回傳一個空的 User
            if (claimsPrincipal?.Identity == null || !claimsPrincipal.Identity.IsAuthenticated)
            {
                return new User();
            }

            // 取出 Id 與 Role
            var idClaim = claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value
                          ?? throw new ArgumentNullException("Id is missing in claims");
            var roleClaim = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value
                            ?? throw new ArgumentNullException("Role is missing in claims");

            var id = int.Parse(idClaim);
            var role = (Role)int.Parse(roleClaim);

            // 自訂 Claim
            var agentIdClaim = claimsPrincipal.FindFirst(CustomClaimTypes.AgentId)?.Value;
            var gaIdClaim = claimsPrincipal.FindFirst(CustomClaimTypes.GaId)?.Value;

            // 非同步從 api 取得使用者
            var userEntity = await userRepo.GetByIdAsync(id)
                               ?? throw new InvalidOperationException("User not found");

            // 建立並回傳 User 物件
            return new User(
                id,
                role,
                userEntity.Lang,
                userEntity.PermissionModuleNames,
                int.TryParse(agentIdClaim, out var parsedAgentId) ? parsedAgentId : null,
                int.TryParse(gaIdClaim, out var parsedGaId) ? parsedGaId : null
            );
        }
    }

}