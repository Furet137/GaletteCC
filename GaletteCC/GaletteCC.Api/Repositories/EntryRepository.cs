using Microsoft.EntityFrameworkCore;

namespace GaletteCC.Api.Repositories
{
    public class EntryRepository
    {

        private readonly AppDbContext db;
        private readonly ILogger<EntryRepository> lg;
        public EntryRepository(AppDbContext dbContext, ILogger<EntryRepository> logger) { db = dbContext; lg = logger; }


        public async Task<Entry?> GetEntryById(Guid id)           //checks entry by id
        {
            Entry? entry = await db.Entries.Where(e => e.Id == id).Include(e => e.Food).SingleOrDefaultAsync();
            return entry;
        }

        public async Task<Entry?> GetUserEntry(Guid userId, Guid dailyEntriesId, Guid id)           //checks entry by id, only inside the given day of the user's journal (read only, not tracked by EF)
        {
            Entry? entry = await db.Users
                .Where(u => u.Id == userId)
                .SelectMany(u => u.Journal.DailyEntries)
                .Where(d => d.Id == dailyEntriesId)
                .SelectMany(d => d.Entries)
                .AsNoTracking()
                .SingleOrDefaultAsync(e => e.Id == id);
            return entry;
        }

        public async Task AddEntry(Entry entry)            //Adds a new entry to the db
        {
            db.Entries.Add(entry);
            await db.SaveChangesAsync();
        }

        public async Task<bool> RemoveEntryById(Guid id)
        {
            Entry? entry = await GetEntryById(id);
            if(entry == null) return false;
            if (entry.Food != null) { db.Foods.Remove(entry.Food); }            //the entry's food is always its own copy, so it always goes with it
            db.Entries.Remove(entry);
            await db.SaveChangesAsync();
            return true;
        }

    }
}
