using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace DrApi.Clients.Models
{
    public class DrChannelsApiResponse
    {
        [JsonPropertyName("items")]
        public List<DrChannelApiModel> Channels { get; set; } = new();
    }
}
