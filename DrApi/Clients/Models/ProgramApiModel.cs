using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace DrApi.Clients.Models
{
    public class ProgramApiModel
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;
        [JsonPropertyName("startDate")]
        public DateTime StartDate { get; set; }
        [JsonPropertyName("endDate")]
        public DateTime EndDate { get; set; }
        [JsonPropertyName("channelId")]
        public int ChannelId { get; set; }
        [JsonPropertyName("item")]
        public ProgramItem Item { get; set; } = new();
        [JsonPropertyName("keywords")]
        public List<string> Keywords { get; set; } = new();
    }
}


