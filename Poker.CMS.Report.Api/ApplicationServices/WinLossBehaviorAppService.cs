using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Helpers;
using Poker.CMS.Common.Helpers.CardHand;
using Poker.CMS.Common.Helpers.CardHand.Interfaces;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Extensions;
using Poker.CMS.Report.Api.Models.Api.Request.WinLossBehavior;
using Poker.CMS.Report.Api.Models.Api.Response.WinLossBehavior;
using Poker.CMS.Report.Infrastructure.Repositories.MongoDB.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.TexasSys.Interface;

namespace Poker.CMS.Report.Api.ApplicationServices
{
    public class WinLossBehaviorAppService : IWinLossBehaviorAppService
    {
        private readonly IRoundSeatLogRepository _roundSeatLog;
        private readonly ICardHandClassifier _cardHandClassifier;
        private readonly IAccountRepository _accountRepository;
        public WinLossBehaviorAppService(IRoundSeatLogRepository roundSeatLog, ICardHandClassifier cardHandClassifier, IAccountRepository accountRepository)
        {
            _roundSeatLog = roundSeatLog;
            _cardHandClassifier = cardHandClassifier;
            _accountRepository = accountRepository;
        }

        public async Task<WinLossBehaviorResponse> Get(QueryProfitForPlayer query)
        {
            var result = new WinLossBehaviorResponse();

            var format = "yyyy-MM-dd HH:mm:ss";
            var startTime = DateTime.ParseExact(query.StartDateTime, format, null);
            var endTime = DateTime.ParseExact(query.EndDateTime, format, null);

            var logs = await _roundSeatLog.GetList(query.ClientUid, startTime, endTime);

            result.ServerHandCardGroups = [.. logs
                .GroupBy(x => x.ServerId)
                .Select(serverGroup => new ServerHandCardGroup
                {
                    ServerId = serverGroup.Key,
                    HandCardProfits = [.. serverGroup
                        .Where(x => !string.IsNullOrEmpty(x.Card))
                        .Select(x => new {
                            Label = x.GetHandLabel(),
                            Profit = x.GoldAdd
                        })
                        .Where(x => !string.IsNullOrEmpty(x.Label))
                        .GroupBy(x => x.Label!)
                        .Select(g => {
                            var type = _cardHandClassifier.HandCardType(g.Key, serverGroup.Key);
                            var profit = g.Average(x => Formatter.GetAmountValue(x.Profit));

                            return new HandCardProfit
                            {
                                HandCard = g.Key!,
                                Profit = $"{profit:N4}",
                                IsSuspicious = (type == CardType.StrongHands && profit < 0) ||  (type == CardType.WeakHands && profit > 0)
                            };
                        })]
                })];


            result.ServerTakeActionGroups = [.. logs
                .GroupBy(x => x.ServerId)
                .Select(serverGroup => new ServerTakeActionGroup
                {
                    ServerId = serverGroup.Key,
                    TakeActionTimes = [.. serverGroup
                        .Where(x => x.AverageBetSeconds >= 0)
                        .Select(x => Math.Round(x.AverageBetSeconds * 0.0001, 2)) 
                        .GroupBy(sec => sec)
                        .OrderBy(g => g.Key)
                        .Select(g => new TakeActionTime
                        {
                            Second = $"{g.Key:N2}",
                            Count = g.Count()
                        })]
                })];


            result.ServerPositionProfitGroups = [.. logs
                .Where(x => x.SeatSort != 0)
                .GroupBy(x => x.ServerId)
                .Select(serverGroup => new ServerPosittionProfitGroup
                {
                    ServerId = serverGroup.Key,
                    ToTalProfit = $"{serverGroup.Sum(x => Formatter.GetAmountValue(x.GoldAdd)):N4}",
                    ToTalShowdownCount = serverGroup.Count(x => x.MaxCardType >= 0),
                    PositionProfits = [.. serverGroup
                        .GroupBy(x => x.SeatSort)
                        .Select(positionGroup =>
                        {
                            var seatSort = positionGroup.Key;
                            var avgProfit = positionGroup.Average(x => Formatter.GetAmountValue(x.GoldAdd));
                            var showdownCount = positionGroup.Count(x => x.MaxCardType >= 0);
                            return new PositionProfit
                            {
                                Position = seatSort,
                                AvgProfit = $"{avgProfit:N4}",
                                ShowdownCount = showdownCount
                            };
                        })]
                })];



            var account = _accountRepository.GetListByClientUid([query.ClientUid]).FirstOrDefault();
            if (account != null) {
                result.PlayerInfo = new PlayerInfo
                {
                    ClientUid = account.ClientUid,
                    Nickname = account.Nickname,
                    CreateTime = Formatter.GetDateTimeString(account.CreateTime),
                    Coin = Formatter.GetAmount(account.Gold1),
                    ExCoin = Formatter.GetAmount(account.Gold0),
                    DeadChips = Formatter.GetAmount(account.Gold2),
                    Diamond = Formatter.GetAmount(account.Gold3),
                };
            }

            return result;
        }
    }
}
