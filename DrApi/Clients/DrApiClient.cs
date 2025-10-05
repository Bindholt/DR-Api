using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using DrApi.Clients.Models;
using DrApi.Dtos;


namespace DrApi.Clients
{
    public class DrApiClient : IDrApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _channelsUrl;
        private readonly string _schedulesUrl;

        public DrApiClient(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _channelsUrl = configuration["DrApi:ChannelsUrl"] ?? throw new ArgumentNullException(nameof(configuration), "DrApi:ChannelsUrl configuration value is missing.");
            _schedulesUrl = configuration["DrApi:SchedulesUrl"] ?? throw new ArgumentNullException(nameof(configuration), "DrApi:SchedulesUrl configuration value is missing.");
        }

        public async Task<List<DrChannelApiModel>> GetChannelsAsync(string channelGroup = "all")
        {
            var response = await _httpClient.GetAsync($"{_channelsUrl}?channel_group={channelGroup}");
            response.EnsureSuccessStatusCode();

            var apiResponse = await response.Content.ReadFromJsonAsync<DrChannelsApiResponse>();

            return apiResponse?.Channels ?? new List<DrChannelApiModel>();
        }

        public async Task<List<ProgramApiModel>> GetProgramsAsync(List<int> channelIds, DateTime date, ProgramQueryOptions? options = null)
        {
            options ??= new ProgramQueryOptions();

            var channelIdsParam = string.Join(",", channelIds);
            var dateParam = date.ToString("yyyy-MM-dd");

            var url = $"{_schedulesUrl}?channels={channelIdsParam}&date={dateParam}" +
                      $"&device={options.Device}&duration={options.Duration}&ff={options.Ff}" +
                      $"&geo_location={options.GeoLocation}&hour={options.Hour}" +
                      $"&is_device_abroad={options.IsDeviceAbroad.ToString().ToLower()}" +
                      $"&lang={options.Lang}&segments={options.Segments}&sub={options.Sub}";

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var apiResponse = await response.Content.ReadFromJsonAsync<List<ProgramApiResponse>>();
            return apiResponse?
                .SelectMany(r => r.Programs)
                .ToList() ?? new List<ProgramApiModel>();
        }
    }
}
