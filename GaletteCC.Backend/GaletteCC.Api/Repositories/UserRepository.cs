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

        public async Task<User?> GetUserByName(string name) { User? user = await db.Users.SingleOrDefaultAsync(u => u.Name == name); return user; }      //checks user by name


        public async Task AddUser(User user)            //Adds a new user to the db
        {
            db.Users.Add(user);
            await db.SaveChangesAsync();
        }

    }
}
