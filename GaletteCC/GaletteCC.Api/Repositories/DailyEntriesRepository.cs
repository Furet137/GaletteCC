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

        public async Task<DailyEntries?> GetDailyEntriesByJournalDate(Guid journalId, DateOnly date)
        {
            DailyEntries? dailyEntries = await db.DailyEntries.Include(d => d.Entries).ThenInclude(e => e.Food).SingleOrDefaultAsync(d => d.JournalId == journalId && d.Date == date);
            return dailyEntries;
            
        }


        public async Task AddToTotalCalories(Guid dailyEntriesId, int calories)          //adds (or subtracts, if negative) calories to a day's stored total, directly in the database
        {
            await db.DailyEntries
                .Where(d => d.Id == dailyEntriesId)
                .ExecuteUpdateAsync(s => s.SetProperty(d => d.TotalCalories, d => d.TotalCalories + calories));
        }


        public async Task AddDailyEntries(DailyEntries dailyEntries)            //Adds a new dailyEntries to the db
        {
            db.DailyEntries.Add(dailyEntries);
            await db.SaveChangesAsync();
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
