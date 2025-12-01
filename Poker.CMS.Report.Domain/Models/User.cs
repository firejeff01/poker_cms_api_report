using Poker.CMS.Common.Enums;

namespace Poker.CMS.Report.Domain.Models
{
    /// <summary>
    /// User model
    /// </summary>
    public class User
    {
        public User()
        {
        }

        public User(
            int id,
            Role role,
            Language lang,
            List<string> permissions,
            int? agentId = null,
            int? gaId = null)
        {
            Id = id;
            Role = role;
            AgentId = agentId;
            GaId = gaId;
            Language = lang;
            Permissions = permissions;
            IsAuthenticated = true;
        }

        public string Name { get; set; } = string.Empty;

        public bool IsAuthenticated { get; } = false;
        public int Id { get; }
        public int? AgentId { get; }
        public int? GaId { get; }
        public Role Role { get; }
        public Language Language { get; set; }
        public List<string> Permissions { get; set; } = new();

        public bool HasPermission(string permission)
        {
            return Permissions.Contains(permission);
        }
    }
}