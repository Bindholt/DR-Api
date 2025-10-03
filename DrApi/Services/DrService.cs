using DrApi.Clients;
using DrApi.Clients.Models;
using DrApi.Dtos;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Threading.Tasks;

namespace DrApi.Services
{
    public class DrService : IDrService
    {
        private readonly IDrApiClient _drApiClient;

        public DrService(IDrApiClient drApiClient)
        {
            _drApiClient = drApiClient;
        }

        public async Task<List<ChannelDto>> GetChannelsAsync()
        {
            var channels = await _drApiClient.GetChannelsAsync();
            return channels.Select(MapToChannelDto).ToList();
        }

        public async Task<List<ProgramDto>> GetProgramsAsync(List<int> channelIds, DateTime date, ProgramQueryOptions? options = null)
        {
            var programs = await _drApiClient.GetProgramsAsync(channelIds, date, options);
            return programs.Select(MapToProgramDto).ToList();
        }

        public async Task<List<ProgramDto>> GetCurrentDrProgramsAsync()
        {
            var drChannelIds = (await GetChannelsAsync()).Where(c => c.IsDrChannel).Select(c => c.Id).ToList();

            var currentTime = DateTime.UtcNow;
            var programs = await GetProgramsAsync(
                drChannelIds,
                currentTime.Date,
                new ProgramQueryOptions()
            );
            var currentPrograms = programs.Where(p => p.StartDate <= currentTime && p.EndDate > currentTime).ToList();
            return currentPrograms;
        }

        public async Task<List<ProgramDto>> GetProgramsByTagAsync(int channelId, string tag)
        {
            var date = DateTime.UtcNow.Date;
            var programs = await GetProgramsAsync(new List<int> { channelId }, date);

            return programs.Where(p => MatchesTag(p, tag)).ToList();
        }

        private bool MatchesTag(ProgramDto program, string tag)
        {
            if (string.IsNullOrWhiteSpace(tag)) return false;

            tag = tag.Trim();

            return
                (program.Keywords != null && program.Keywords.Any(k => k.Contains(tag, StringComparison.OrdinalIgnoreCase))) ||
                (!string.IsNullOrEmpty(program.Title) && program.Title.Contains(tag, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrEmpty(program.Description) && program.Description.Contains(tag, StringComparison.OrdinalIgnoreCase));
        }

        public ProgramDto MapToProgramDto(ProgramApiModel apiModel)
        {
            return new ProgramDto
            {
                Id = apiModel.Id.ToString(),
                StartDate = apiModel.StartDate,
                EndDate = apiModel.EndDate,
                Description = apiModel.Item?.Description ?? string.Empty,
                Title = apiModel.Item?.Title ?? string.Empty,
                ChannelId = apiModel.ChannelId,
                Keywords = apiModel.Keywords ?? new List<string>()
            };
        }

        public ChannelDto MapToChannelDto(DrChannelApiModel apiModel)
        {
            return new ChannelDto
            {
                Id = apiModel.Id,
                Name = apiModel.Name,
                IsDrChannel = apiModel.CustomFields?.IsBrandChannel == "True"
            };
        }

        
    }
}