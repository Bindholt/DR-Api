using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace DrApi.Clients.Models
{
    public class DrChannelApiModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("title")]
        public string Name { get; set; } = string.Empty;
        [JsonPropertyName("customFields")]
        public DrChannelCustomFields CustomFields { get; set; } = new();
    }
}
