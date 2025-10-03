using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace DrApi.Clients.Models
{
    public class DrChannelCustomFields
    {
        [JsonPropertyName("isBrandChannel")]
        public string IsBrandChannel { get; set; } = string.Empty;
    }
}
