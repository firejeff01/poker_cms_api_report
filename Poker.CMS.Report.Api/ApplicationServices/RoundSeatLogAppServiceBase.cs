using Poker.CMS.Common.Helpers;
using ApiResponseSummary = Poker.CMS.Report.Api.Models.Api.Response.RoundSeatLog.RoundSeatLogSummary;

using MongoEntity = Poker.CMS.Report.Infrastructure.Entities.MongoDB;

namespace Poker.CMS.Report.Api.ApplicationServices
{
    public class RoundSeatLogAppServiceBase
    {
        public RoundSeatLogAppServiceBase()
        {
        }

        public ApiResponseSummary ConvertToApiSummary(MongoEntity.RoundSeatLogSummary summary, MongoEntity.RoundSeatLogSummary previous)
        {
            if (summary == null)
            {
                return new ApiResponseSummary();
            }

            var response = new ApiResponseSummary
            {
                PlayerCount = summary.PlayerCount,
                Contribution = Formatter.GetAmount(summary.Contribution),
                RoundCount = summary.RoundCount,
                GoldAdd = Formatter.GetAmount(summary.GoldAdd),
                RakeGold = Formatter.GetAmount(summary.RakeGold),
            };

            response.PlayerCountPrevious = previous.PlayerCount;
            response.PlayerCountIncrease = Formatter.GetIncreasePercentage(summary.PlayerCount, previous.PlayerCount);
            response.PlayerCountTrend = Formatter.GetDataTrend(summary.PlayerCount, previous.PlayerCount);

            response.ContributionPrevious = Formatter.GetAmount(previous.Contribution);
            response.ContributionIncrease = Formatter.GetIncreasePercentage(summary.Contribution, previous.Contribution);
            response.ContributionTrend = Formatter.GetDataTrend(summary.Contribution, previous.Contribution);

            response.RoundCountPrevious = previous.RoundCount;
            response.RoundCountIncrease = Formatter.GetIncreasePercentage(summary.RoundCount, previous.RoundCount);
            response.RoundCountTrend = Formatter.GetDataTrend(summary.RoundCount, previous.RoundCount);

            response.GoldAddPrevious = Formatter.GetAmount(previous.GoldAdd);
            response.GoldAddIncrease = Formatter.GetIncreasePercentage(summary.GoldAdd, previous.GoldAdd);
            response.GoldAddTrend = Formatter.GetDataTrend(summary.GoldAdd, previous.GoldAdd);

            response.RakeGoldPrevious = Formatter.GetAmount(previous.RakeGold);
            response.RakeGoldIncrease = Formatter.GetIncreasePercentage(summary.RakeGold, previous.RakeGold);
            response.RakeGoldTrend = Formatter.GetDataTrend(summary.RakeGold, previous.RakeGold);

            return response;
        }
    }
}
