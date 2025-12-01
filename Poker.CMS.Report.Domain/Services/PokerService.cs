using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Report.Domain.DTOs;

namespace Poker.CMS.Report.Domain.Services
{
    public static class PokerService
    {
        public static string CombineCard(string card1, string card2, string card3)
        {
            var card = ConvertCardToPokerValue(card1, " ");

            if (!string.IsNullOrEmpty(card2))
                card += $"; \n {ConvertCardToPokerValue(card2, " ")}";

            if (!string.IsNullOrEmpty(card3))
                card += $"; \n {ConvertCardToPokerValue(card3, " ")}";

            return card;
        }

        public static string ConvertCardToPokerValue(string cardValues, string separator = ",")
        {
            if (string.IsNullOrEmpty(cardValues))
            {
                return string.Empty;
            }

            var cardArray = cardValues.Split(',');
            var pokerValues = new List<string>();

            foreach (var card in cardArray)
            {
                if (int.TryParse(card, out int intValue))
                {
                    var result = ConvertToPoker(intValue);

                    if (result.Result)
                    {
                        pokerValues.Add(result.PokerValue);
                    }
                }
            }

            return string.Join(separator, pokerValues);
        }

        public static Card ConvertToPoker(int value)
        {
            if (value < 1 || value > 73)
            {
                return new Card
                {
                    Result = false,
                    Msg = "數值錯誤,請填寫1~73的數字"
                };
            }
            else
            {
                string suit = string.Empty;
                string number = string.Empty;

                if (value >= 1 && value <= 13)
                {
                    suit = Suit.Clubs.GetDescription(); //"☘️";
                    number = GetNumberFromValue(value - 20 * (int)Suit.Clubs);
                }
                else if (value >= 21 && value <= 33)
                {
                    suit = Suit.Diamonds.GetDescription(); //"🔶";
                    number = GetNumberFromValue(value - 20 * (int)Suit.Diamonds);
                }
                else if (value >= 41 && value <= 53)
                {
                    suit = Suit.Hearts.GetDescription(); //"❤️";
                    number = GetNumberFromValue(value - 20 * (int)Suit.Hearts);
                }
                else if (value >= 61 && value <= 73)
                {
                    suit = Suit.Spades.GetDescription(); //"♠";
                    number = GetNumberFromValue(value - 20 * (int)Suit.Spades);
                }

                return new Card
                {
                    Result = true,
                    Msg = "ok",
                    PokerValue = number + suit
                };
            }
        }

        /// <summary>
        /// 轉成圖片路徑的清單
        /// </summary>
        /// <param name="cardValues"></param>
        /// <param name="imageRootPath"></param>
        /// <returns></returns>
        public static List<string>? GetImagePathList(string cardValues, string imageRootPath = "wwwroot/image/poker")
        {
            if (string.IsNullOrEmpty(cardValues))
                return null;

            var cards = cardValues.Split(',');
            var pathList = new List<string>();

            foreach (var card in cards)
            {
                pathList.Add($"{imageRootPath}/{card}.png");
            }

            return pathList;
        }
        private static string GetNumberFromValue(int value)
        {
            switch (value)
            {
                case 1:
                    return "A";

                case 11:
                    return "J";

                case 12:
                    return "Q";

                case 13:
                    return "K";

                default:
                    return value.ToString();
            }
        }

        /// <summary>
        /// 取得牌型名稱
        /// The card types are as follows:
        ///
        /// | 牌型編號 | 牌型名稱 | 短牌時 |
        /// |---------|-------|--------|
        /// | 0       | 高牌   | -      |
        /// | 1       | 對子   | -      |
        /// | 2       | 雙對   | -      |
        /// | 3       | 三條   | -      |
        /// | 4       | 順子   | -      |
        /// | 5       | 同花   | 葫蘆   |
        /// | 6       | 葫蘆   | 同花   |
        /// | 7       | 鐵支   | -      |
        /// | 8       | 同花順 | -      |
        /// | 9       | 同花大順 | -   |
        /// </summary>
        public static string? GetCardType(int cardType, ServerId serverId)
        {
            if (cardType < 0)
                return null;

            // 短牌的定義不同 要參考牌型編號的定義
            var shortServerIds = new[] { ServerId.SixPlus, ServerId.TestSixPlus };

            if (shortServerIds.Contains(serverId))
            {
                if (cardType == 5)
                    cardType = 6; // 同花 -> 葫蘆
                else if (cardType == 6)
                    cardType = 5; // 葫蘆 -> 同花
            }

            return ((PokerCardType)cardType).GetText();
        }

        /// <summary>
        /// round_seat_log.max_card_0 ~ max_card_2 的第一碼是牌型編號
        /// 第一個逗點之後才需要顯示
        /// 例如 7,4,24,44,64,33 => 4,24,44,64,33
        /// </summary>
        /// <param name="input">The input.</param>
        /// <returns></returns>
        public static string GetMaxCard(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return string.Empty;
            }
            else
            {
                return input.Substring(input.IndexOf(",") + 1);
            }
        }
    }
}