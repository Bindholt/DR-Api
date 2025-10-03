using DrApi.Dtos;
using DrApi.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DrApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProgramsController : ControllerBase
    {
        private readonly IDrService _drService;

        public ProgramsController(IDrService drService)
        {
            _drService = drService;
        }

        [HttpGet("dr/current")]
        public async Task<ActionResult<List<ProgramDto>>> GetCurrentDrPrograms()
        {
            var programsNow = await _drService.GetCurrentDrProgramsAsync();
            return Ok(programsNow);
        }

        [HttpGet("{channelId}/search")]
        public async Task<ActionResult<List<ProgramDto>>> GetProgramsByTag(int channelId, [FromQuery] string tag)
        {
            if (string.IsNullOrWhiteSpace(tag))
                return BadRequest("Tag must be provided.");

            var programs = await _drService.GetProgramsByTagAsync(channelId, tag);
            return Ok(programs);
        }
    }
}
