using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Extensions;

namespace Poker.CMS.Report.Domain.Helpers
{
    public static class EnumCacheHelper
    {
        public static readonly Dictionary<SeaType, string> SeaTypeText =
        Enum.GetValues(typeof(SeaType)).Cast<SeaType>()
            .ToDictionary(x => x, x => x.GetText());

        public static readonly Dictionary<TableType, string> TableTypeText =
            Enum.GetValues(typeof(TableType)).Cast<TableType>()
                .ToDictionary(x => x, x => x.GetText());

        public static readonly Dictionary<ServerId, string> ServerDesc =
            Enum.GetValues(typeof(ServerId)).Cast<ServerId>()
                .ToDictionary(x => x, x => x.GetLocalizedDescription());

        public static readonly Dictionary<ServerId, string> ServerText =
            Enum.GetValues(typeof(ServerId)).Cast<ServerId>()
                .ToDictionary(x => x, x => x.GetText());

        public static readonly Dictionary<RoundType, string> RoundTypeDesc =
            Enum.GetValues(typeof(RoundType)).Cast<RoundType>()
                .ToDictionary(x => x, x => x.GetLocalizedDescription());

        public static readonly Dictionary<GoldCause, string> GoldCauseText =
            Enum.GetValues(typeof(GoldCause)).Cast<GoldCause>()
                .ToDictionary(x => x, x => x.GetText());

        public static readonly Dictionary<AF, string> AFDesc =
            Enum.GetValues(typeof(AF)).Cast<AF>()
                .ToDictionary(x => x, x => x.GetLocalizedDescription());
    }
}
