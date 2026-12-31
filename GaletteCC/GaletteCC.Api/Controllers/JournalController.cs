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
            Guid userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

             EntryCreationResponse? response = await journalService.CreateEntry(userId, dailyId, request);

            if (response != null) { return Ok(response); }
            return Problem();

        }

        [Authorize] 
        [HttpDelete("delete-entry/{dailyId}/{entryId}")]
        public async Task<IActionResult> DeleteEntry(Guid dailyId, Guid entryId)                  //Deletes an entry and deletes food too if food isnt in favorites
        {
            Guid userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            bool success = await journalService.DeleteEntry(userId, dailyId, entryId);

            if (success) { return Ok(); }
            return NotFound();
        }

        [Authorize]
        [HttpGet("get-day/{date}")]
        public async Task<ActionResult<DailyEntriesResponse>> GetDailyEntries(DateOnly date)         //Gets all info for 1 day object
        {
            Guid userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            DailyEntriesResponse? ds = await journalService.GetDailyEntries(userId, date);
            if (ds == null) { return NotFound(); }

            return Ok(ds);

        }

        [Authorize]
        [HttpPost("create-day/{date}")]
        public async Task<IActionResult> CreateDay(DateOnly date)           //Adds a new day to the user's journal
        {
            string idText = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            Guid userId = Guid.Parse(idText);

            bool success = await journalService.CreateDailyEntries(userId, date);
            if(success) { return Ok(); }
            return BadRequest();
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
