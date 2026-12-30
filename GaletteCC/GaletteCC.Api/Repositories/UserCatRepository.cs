using Microsoft.EntityFrameworkCore;

namespace GaletteCC.Api.Repositories
{
    public class UserCatRepository
    {

        private readonly AppDbContext db;
        private readonly ILogger<UserCatRepository> lg;
        public UserCatRepository(AppDbContext dbContext, ILogger<UserCatRepository> logger) { db = dbContext; lg = logger; }


        public async Task<List<UserCat>> GetUserCats(Guid userId)            //fetches every cat the user has unlocked, with each cat's info loaded
        {
            List<UserCat> userCats = await db.UserCats
                .Include(uc => uc.Cat)
                .Where(uc => uc.User.Id == userId)
                .ToListAsync();
            return userCats;
        }


        public async Task<UserCat?> GetUserCat(Guid userId, int catId)            //the user's unlock for this cat, null if they dont have it yet
        {
            UserCat? userCat = await db.UserCats.SingleOrDefaultAsync(uc => uc.UserId == userId && uc.CatId == catId);
            return userCat;
        }


        public async Task AddUserCat(UserCat userCat)          //Adds a new unlocked cat to the db (built by the service)
        {
            db.UserCats.Add(userCat);
            await db.SaveChangesAsync();
        }


        public async Task Save()            //saves changes made to user cats loaded from this repository (like Found++)
        {
            await db.SaveChangesAsync();
        }

    }
}
