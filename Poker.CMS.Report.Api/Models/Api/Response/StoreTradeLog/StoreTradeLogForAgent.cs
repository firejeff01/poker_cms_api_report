using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.StoreTradeLog
{
    public class StoreTradeLogForAgent
    {
        [JsonPropertyName("ID")]
        public long Id { get; set; }

        [JsonPropertyName("Order_id")]
        public string OrderId { get; set; }

        [JsonPropertyName("Account")]
        public string? Account { get; set; }

        [JsonPropertyName("Nickname")]
        public string? Nickname { get; set; }

        [JsonPropertyName("Product_id")]
        public int Product_id { get; set; }

        [JsonPropertyName("Product_name")]
        public string Product_name { get; set; }

        [JsonPropertyName("Gold")]
        public long Gold { get; set; }

        [JsonPropertyName("Ga_split")]
        public int GaSplit { get; set; }

        [JsonPropertyName("Ga_split_gold")]
        public long GaSplitGold { get; set; }

        [JsonPropertyName("Agent_split")]
        public int AgentSplit { get; set; }

        [JsonPropertyName("Agent_split_gold")]
        public long AgentSplitGold { get; set; }

        [JsonPropertyName("Create_time")]
        public long CreateTime { get; set; }
    }
}
