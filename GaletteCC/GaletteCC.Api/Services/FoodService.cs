namespace GaletteCC.Api.Services
{
    public class FoodService
    {
        private readonly FoodRepository repo;
        private readonly ILogger<FoodService> lg;

        public FoodService(FoodRepository foodRepo, ILogger<FoodService> logger) { repo = foodRepo; lg = logger; }



        public async Task<bool> AddFavoriteFood(Guid user, FoodRequest foodRequest)
        {
            Food f = new Food { Name = foodRequest.Name, Protein = foodRequest.Protein, CarboHydrates = foodRequest.Carbs, Fats = foodRequest.Fats, RefQuantity = foodRequest.RefQuantity, Calories = foodRequest.Calories, UserId = user};


            await repo.AddFood(f);

            return true;

        }

        public async Task<List<FoodResponse>> GetFavorites(Guid user)
        {
            List<Food> foods = await repo.GetUserFavorites(user);
            List<FoodResponse> response = new List<FoodResponse>();

            foreach (Food food in foods)
            {
                response.Add(FoodToResponse(food));
            }

            return response;
        }

        public async Task<bool > DeleteFavoriteFood(Guid food)
        {
            bool response = await repo.RemoveFoodById(food);
            return response;
        }


        private FoodResponse FoodToResponse(Food food)
        {
            FoodResponse f = new FoodResponse
            {
                Id = food.Id,
                Name = food.Name,
                Protein = food.Protein,
                Carbs = food.CarboHydrates,
                Fats = food.Fats,
                RefQuantity = food.RefQuantity,
                Calories = food.Calories
            };
            return f;
        }

    }
}
