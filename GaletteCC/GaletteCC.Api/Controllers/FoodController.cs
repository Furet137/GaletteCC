 using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GaletteCC.Api.Controllers
{
    [Route("food")]
    [ApiController]
    public class FoodController : ControllerBase
    {
        private readonly FoodService foodService;
        private readonly ILogger<FoodController> lg;

        public FoodController(FoodService service, ILogger<FoodController> logger) { foodService = service; lg = logger; }


        [Authorize]
        [HttpPost("create")]

        public async Task<IActionResult> CreateFavoriteFood(FoodRequest foodReq)
        {
            string idText = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            Guid userId = Guid.Parse(idText);

            bool success = await foodService.AddFavoriteFood(userId, foodReq);
            if (success)
            {
                return Ok();
            }
            return BadRequest();
        }
        [Authorize]
        [HttpGet("get-favorites")]
        public async Task<IActionResult> GetFavorites()
        {
            string idText = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            Guid userId = Guid.Parse(idText);

            List<FoodResponse> foods = await foodService.GetFavorites(userId);

            return Ok(foods);

        }
        [Authorize]
        [HttpDelete("delete/{foodId}")]
        public async Task<IActionResult> DeleteFavoriteFood(Guid foodId)
        {
            string idText = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            Guid userId = Guid.Parse(idText);

            bool success = await foodService.DeleteFavoriteFood(userId, foodId);
            if (success) { return Ok(); }
            return NotFound();
        }
    }
}
