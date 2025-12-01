using Poker.CMS.Report.Api.Utils;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;

namespace Poker.CMS.Report.Api.Extensions
{
    public static  class RoundSeatLogExtensions
    {
        public static string? GetHandLabel(this RoundSeatLog log)
        {
            if (string.IsNullOrEmpty(log.Card)) return null;

            var parts = log.Card.Split(',');
            if (parts.Length != 2) return null;

            if (!int.TryParse(parts[0], out var card1)) return null;
            if (!int.TryParse(parts[1], out var card2)) return null;

            return CardUtils.ConvertToHandLabel(card1, card2);
        }
    }
}
