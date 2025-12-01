namespace Poker.CMS.Report.Domain.Models
{
    /// <summary>
    /// 玩家帳號
    /// </summary>
    public class Account
    {
        public Account()
        {
        }

        public Account(Infrastructure.Entities.TexasSys.Account entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            Uid = entity.Uid;
            ClientUid = entity.ClientUid;
            ClientAccount = entity.ClientAccount;
            Nickname = entity.Nickname;
            AgentId = entity.AgentId;
            GaId = entity.GaId;
        }

        public long Uid { get; set; }

        public long ClientUid { get; set; }
        public string ClientAccount { get; set; }

        public string Nickname { get; set; }
        public int AgentId { get; set; }

        public int GaId { get; set; }
    }
}