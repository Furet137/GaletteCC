using Microsoft.EntityFrameworkCore;

namespace GaletteCC.Api.Repositories
{
    public class CatRepository
    {

        private readonly AppDbContext db;
        private readonly ILogger<CatRepository> lg;
        public CatRepository(AppDbContext dbContext, ILogger<CatRepository> logger) { db = dbContext; lg = logger; }


        public async Task<List<Cat>> GetAllCats()            //fetches every cat in the catalog
        {
            List<Cat> cats = await db.Cats.ToListAsync();
            return cats;
        }


        public async Task<Cat?> GetCatByName(string name)            //finds the cat with this name, null if there isn't one
        {
            Cat? cat = await db.Cats.FirstOrDefaultAsync(c => c.Name == name);
            return cat;
        }

    }
}
