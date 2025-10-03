using DrApi.Dtos;
using DrApi.Clients.Models;

namespace DrApi.Clients
{
    public interface IDrApiClient
    {
        Task<List<DrChannelApiModel>> GetChannelsAsync(string channelGroup = "all");
        Task<List<ProgramApiModel>> GetProgramsAsync(
            List<int> channelIds,
            DateTime date,
            ProgramQueryOptions? options = null
        );
    }
}