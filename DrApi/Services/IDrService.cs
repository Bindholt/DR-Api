using System.Collections.Generic;
using System.Threading.Tasks;
using DrApi.Dtos;
using DrApi.Clients.Models;

namespace DrApi.Services
{
	public interface IDrService
	{
		Task<List<ChannelDto>> GetChannelsAsync();
		Task<List<ProgramDto>> GetProgramsAsync(List<int> channelIds, DateTime date, ProgramQueryOptions? options = null);
		Task<List<ProgramDto>> GetCurrentDrProgramsAsync();
		ProgramDto MapToProgramDto(ProgramApiModel apiModel);
		ChannelDto MapToChannelDto(DrChannelApiModel apiModel);
		Task<List<ProgramDto>> GetProgramsByTagAsync(int channelId, string tag);
    }
}