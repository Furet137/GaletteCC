using Microsoft.EntityFrameworkCore;

namespace GaletteCC.Api.Repositories
{
    public class FoodRepository
    {

        private readonly AppDbContext db;
        private readonly ILogger<FoodRepository> lg;
        public FoodRepository(AppDbContext dbContext, ILogger<FoodRepository> logger) { db = dbContext; lg = logger; }


        public async Task<Food?> GetFoodById(Guid id)           //checks food by id
        {
            Food? food = await db.Foods.SingleOrDefaultAsync(x => x.Id == id);
            return food;
        }

        public async Task<List<Food>> GetUserFavorites(Guid user)      //fetches all foods related to a user marked as favorites
        {
            List<Food> foods = await db.Foods.Where(f => f.UserId == user).ToListAsync();

            return foods;
        }


        public async Task AddFood(Food food)            //Adds a new food to the db
        {
            db.Foods.Add(food);
            await db.SaveChangesAsync();
        }

        public async Task<bool> RemoveFoodById(Guid id)
        {
            Food? food = await GetFoodById(id);
            if(food == null) return false;
            db.Foods.Remove(food);
            await db.SaveChangesAsync();
            return true;
        }

    }
}
