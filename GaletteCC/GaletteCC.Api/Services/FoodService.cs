namespace GaletteCC.Api.Services
{
    public class FoodService : UserOwnedService
    {
        private readonly ILogger<FoodService> lg;

        public FoodService(FoodRepository foodRepo, DailyEntriesRepository dailyEntriesRepo, EntryRepository entryRepo, ILogger<FoodService> logger) : base(foodRepo, dailyEntriesRepo, entryRepo) { lg = logger; }



        public async Task<bool> AddFavoriteFood(Guid user, FoodRequest foodRequest)
        {
            if (foodRequest.Calories <= 0 || foodRequest.RefQuantity <= 0) { return false; }
            if (foodRequest.Protein < 0 || foodRequest.Carbs < 0 || foodRequest.Fats < 0) { return false; }
            Food f = new Food { Name = foodRequest.Name, Protein = foodRequest.Protein, CarboHydrates = foodRequest.Carbs, Fats = foodRequest.Fats, RefQuantity = foodRequest.RefQuantity, Calories = foodRequest.Calories, UserId = user};


            await foodRepo.AddFood(f);

            return true;

        }

        public async Task<List<FoodResponse>> GetFavorites(Guid user)
        {
            List<Food> foods = await foodRepo.GetUserFavorites(user);
            List<FoodResponse> response = new List<FoodResponse>();

            foreach (Food food in foods)
            {
                response.Add(FoodToResponse(food));
            }

            return response;
        }

        public async Task<bool> DeleteFavoriteFood(Guid user, Guid foodId)          //Deletes a favorite, returns false if the user has no food with this id
        {
            Food? food = await FindUserObject<Food>(user, foodId);
            if (food == null) { lg.LogInformation("Food not found for this user"); return false; }

            bool response = await foodRepo.RemoveFoodById(food.Id);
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
