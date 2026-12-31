using Microsoft.EntityFrameworkCore;

namespace GaletteCC.Api.Repositories
{
    public class UserRepository
    {

        private readonly AppDbContext db;
        private readonly ILogger<UserRepository> lg;
        public UserRepository(AppDbContext dbContext, ILogger<UserRepository> logger) { db = dbContext; lg = logger; }
        

        public async Task<User?> GetUserById(Guid id)           //checks user by id
        {
            User? user = await db.Users.SingleOrDefaultAsync(u => u.Id == id);
            return user;
        }

        public async Task<User?> GetFullUserById(Guid id)           //loads the user with his favorites, journal, days, entries and their foods
        {
            User? user = await db.Users
                .Include(u => u.Favorites)
                .Include(u => u.Journal)
                    .ThenInclude(j => j.DailyEntries)
                        .ThenInclude(d => d.Entries)
                            .ThenInclude(e => e.Food)
                .SingleOrDefaultAsync(u => u.Id == id);
            return user;
        }

        public async Task<User?> GetUserByName(string name) { User? user = await db.Users.SingleOrDefaultAsync(u => u.Name == name); return user; }      //checks user by name


        public async Task AddUser(User user)            //Adds a new user to the db
        {
            db.Users.Add(user);
            await db.SaveChangesAsync();
        }

        public async Task<bool> RemoveUserById(Guid id)
        {
            User? user = await GetUserById(id);
            if(user == null) return false;
            db.Users.Remove(user);
            await db.SaveChangesAsync();
            return true;
        }


        public async Task Save()            //saves changes made to users loaded from this repository (like Rolls--)
        {
            await db.SaveChangesAsync();
        }

    }
}
