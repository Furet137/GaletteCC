using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GaletteCC.Api.Controllers
{
    [Route("cat")]
    [ApiController]
    public class CatController : ControllerBase
    {
        private readonly CatService catService;
        private readonly ILogger<CatController> lg;

        public CatController(CatService service, ILogger<CatController> logger) { catService = service; lg = logger; }



        [Authorize]
        [HttpGet("get-cats")]
        public async Task<IActionResult> GetCats()              //returns a list of all the unlockable cats
        {
            List<Cat> cats = await catService.GetCats();
            return Ok(cats);
        }


        [Authorize]
        [HttpGet("get-usercats")]

        public async Task<IActionResult> GetUserCats()                  //returns a list of all the user's unlocked cats
        {
            string idText = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            Guid userId = Guid.Parse(idText);
            List<UserCat> cats =  await catService.GetUserCats(userId);
            return Ok(cats);

        }


        [Authorize]
        [HttpGet("roll")]
        public async Task<IActionResult> RollCat()                      //Rolls random cat and returns the cat to the frntend, if duplicate add 1 to the specific usercat if new add new usercat corresponding to rolled cat
        {
            string idText = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            Guid userId = Guid.Parse(idText);

            RollResponse? response = await catService.RollCat(userId);
            if(response != null) { return Ok(response); }
            return Problem("Something went wrong.");
        }
    }
}
