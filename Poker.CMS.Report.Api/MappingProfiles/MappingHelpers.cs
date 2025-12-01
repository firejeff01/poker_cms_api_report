using MongoDB.Bson;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Extensions;

namespace Poker.CMS.Report.Api.MappingProfiles
{
    public static class MappingHelpers
    {
        public static QueryDateMode? GetQueryDateMode(string dateMode)
        {
            if (string.IsNullOrEmpty(dateMode))
            {
                return null;
            }
            else return EnumExtensions.GetEnumValueFromDateModeAttr<QueryDateMode>(dateMode);
        }

        public static List<long> GetClientUidList(string excelClientUid)
        {
            if (!string.IsNullOrEmpty(excelClientUid))
            {
                return excelClientUid.TrimEnd(',').Split(',')
                                 .Select(long.Parse)
                                 .ToList();
            }

            return null;
        }

        public static long? GetClientUid(string clientUid)
        {
            if (string.IsNullOrEmpty(clientUid))
                return null;
            return long.Parse(clientUid);
        }

        public static List<ObjectId> GetExcelIdList(string excelIdList)
        {
            if (!string.IsNullOrEmpty(excelIdList))
            {
                var idList = excelIdList.TrimEnd(',').Split(',').ToList();
                return idList.Select(x => new ObjectId(x)).ToList();
            }

            return null;
        }
    }
}