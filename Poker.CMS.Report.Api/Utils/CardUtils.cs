namespace Poker.CMS.Report.Api.Utils
{
    public class CardUtils
    {
        private static readonly string[] Ranks = { "", "A", "2", "3", "4", "5", "6", "7", "8", "9", "T", "J", "Q", "K" };
        private static readonly Dictionary<int, string> Suits = new()
        {
            { 0, "c" }, // Clubs
            { 1, "d" }, // Diamonds
            { 2, "h" }, // Hearts
            { 3, "s" }  // Spades
        };

        public static (string Suit, string Rank) ParseCard(int cardNum)
        {
            var suitIndex = (cardNum - 1) / 20;
            var rankNum = ((cardNum - 1) % 20) + 1;

            string suit = Suits.ContainsKey(suitIndex) ? Suits[suitIndex] : "?";
            string rank = rankNum >= 1 && rankNum <= 13 ? Ranks[rankNum] : "?";

            return (suit, rank);
        }

        public static string ConvertToHandLabel(int card1, int card2)
        {
            var c1 = ParseCard(card1);
            var c2 = ParseCard(card2);

            var rankOrder = new List<string> { "A", "K", "Q", "J", "T", "9", "8", "7", "6", "5", "4", "3", "2" };
            var r1Index = rankOrder.IndexOf(c1.Rank);
            var r2Index = rankOrder.IndexOf(c2.Rank);

            string highRank = c1.Rank;
            string lowRank = c2.Rank;

            if (r2Index < r1Index)
            {
                highRank = c2.Rank;
                lowRank = c1.Rank;
            }

            if (c1.Rank == c2.Rank) return $"{c1.Rank}{c2.Rank}";
            if (c1.Suit == c2.Suit) return $"{highRank}{lowRank}s";
            return $"{highRank}{lowRank}o";
        }
    }
}
