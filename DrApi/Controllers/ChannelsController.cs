using DrApi.Dtos;
using DrApi.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DrApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChannelsController : ControllerBase
    {
        private readonly IDrService _drService;

        public ChannelsController(IDrService drService)
        {
            _drService = drService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ChannelDto>>> GetChannels()
        {
            var channels = await _drService.GetChannelsAsync();
            return Ok(channels);
        }
    }
}
