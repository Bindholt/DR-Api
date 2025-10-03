using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace DrApi.Clients.Models
{
    public class ProgramItem
    {
        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;
        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;
    }
}


