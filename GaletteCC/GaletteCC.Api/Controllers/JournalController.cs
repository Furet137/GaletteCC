using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GaletteCC.Api.Controllers
{
    [Route("journal")]
    [ApiController]
    public class JournalController : ControllerBase
    {
        private readonly JournalService journalService;
        private readonly ILogger<JournalController> lg;

        public JournalController(JournalService service, ILogger<JournalController> logger) { journalService = service; lg = logger; }


        [Authorize]
        [HttpPost("create-entry/{dailyId}")]


        public async Task<IActionResult> CreateEntry(Guid dailyId, EntryRequest request) //Creates entry
        {
            bool success = await journalService.CreateEntry(dailyId, request);

            if (success) { return Ok(); }
            return BadRequest();

        }

        [Authorize] 
        [HttpDelete("delete-entry/{dailyId}")]
        public async Task<IActionResult> DeleteEntry(Guid dailyId)                  //Deletes an entry and deletes food too if food isnt in favorites
        {
            await journalService.DeleteEntry(dailyId);
            return Ok();
        }

        [Authorize]
        [HttpGet("get-entries/{journalId}")]
        public async Task<ActionResult<DailyEntriesResponse>> GetDailyEntries(Guid journalId, DateOnly date)         //Gets all info for 1 day object
        {
            DailyEntriesResponse ds = await journalService.GetDailyEntries(journalId, date);

            return Ok(ds);

        }

        [Authorize]
        [HttpGet("get-journal")]

        public async Task<ActionResult<JournalResponse>> GetJournal()                 //Gets all days recorded in the journal of the user who sent the request
        {
            Guid userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            JournalResponse j = await journalService.GetJournal(userId);

            return Ok(j);
        }


    }
}
