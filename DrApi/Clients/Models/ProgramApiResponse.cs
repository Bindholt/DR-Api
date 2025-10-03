using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace DrApi.Clients.Models
{
    public class ProgramApiResponse
    {
        [JsonPropertyName("schedules")]
        public List<ProgramApiModel> Programs { get; set; } = new();
    }
}
