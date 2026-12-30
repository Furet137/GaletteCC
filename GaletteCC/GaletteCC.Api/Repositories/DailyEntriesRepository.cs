using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace GaletteCC.Api.Repositories
{
    public class DailyEntriesRepository
    {

        private readonly AppDbContext db;
        private readonly ILogger<DailyEntriesRepository> lg;
        public DailyEntriesRepository(AppDbContext dbContext, ILogger<DailyEntriesRepository> logger) { db = dbContext; lg = logger; }


        public async Task<DailyEntries?> GetDailyEntriesById(Guid id)           //checks dailyEntries by id
        {
            DailyEntries? dailyEntries = await db.DailyEntries.SingleOrDefaultAsync(x => x.Id == id);
            return dailyEntries;
        }

        public async Task<DailyEntries?> GetUserDailyEntries(Guid userId, Guid id)           //checks dailyEntries by id, only inside the user's journal (read only, not tracked by EF)
        {
            DailyEntries? dailyEntries = await db.Users
                .Where(u => u.Id == userId)
                .SelectMany(u => u.Journal.DailyEntries)
                .AsNoTracking()
                .SingleOrDefaultAsync(d => d.Id == id);
            return dailyEntries;
        }

        public async Task<DailyEntries?> GetDailyEntriesByJournalDate(Guid journalId, DateOnly date)
        {
            DailyEntries? dailyEntries = await db.DailyEntries.Include(d => d.Entries).ThenInclude(e => e.Food).SingleOrDefaultAsync(d => d.JournalId == journalId && d.Date == date);
            return dailyEntries;
            
        }


        public async Task AddToTotals(Guid dailyEntriesId, int calories, int protein, int carbs, int fats)          //adds (or subtracts, if negative) to a day's stored totals, directly in the database
        {
            await db.DailyEntries
                .Where(d => d.Id == dailyEntriesId)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(d => d.TotalCalories, d => d.TotalCalories + calories)
                    .SetProperty(d => d.TotalProtein, d => (d.TotalProtein ?? 0) + protein)          //?? 0 because null + a number stays null in SQL
                    .SetProperty(d => d.TotalCarboHydrates, d => (d.TotalCarboHydrates ?? 0) + carbs)
                    .SetProperty(d => d.TotalFats, d => (d.TotalFats ?? 0) + fats));
        }


        public async Task<bool> AddDailyEntries(DailyEntries dailyEntries)            //Adds a new dailyEntries to the db, returns false if the journal already has a day for that date
        {
            bool exists = await db.DailyEntries.AnyAsync(d => d.JournalId == dailyEntries.JournalId && d.Date == dailyEntries.Date);
            if (exists) { return false; }

            db.DailyEntries.Add(dailyEntries);
            await db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveDailyEntriesById(Guid id)
        {
            DailyEntries? dailyEntries = await GetDailyEntriesById(id);
            if(dailyEntries == null) return false;
            db.DailyEntries.Remove(dailyEntries);
            await db.SaveChangesAsync();
            return true;
        }

    }
}
