using Microsoft.EntityFrameworkCore;

namespace GaletteCC.Api.Repositories
{
    public class JournalRepository
    {

        private readonly AppDbContext db;
        private readonly ILogger<JournalRepository> lg;
        public JournalRepository(AppDbContext dbContext, ILogger<JournalRepository> logger) { db = dbContext; lg = logger; }


        public async Task<Journal?> GetJournalById(Guid id)           //checks journal by id
        {
            Journal? journal = await db.Journals.SingleOrDefaultAsync(x => x.Id == id);
            return journal;
        }
        public async Task<Journal?> GetJournalByUser(Guid userId)           //the user's journal without its days
        {
            Journal? journal = await db.Users
                .Where(u => u.Id == userId)
                .Select(u => u.Journal)
                .SingleOrDefaultAsync();
            return journal;
        }

        public async Task<Journal?> GetJournalWithDatesByUser(Guid userId)
        {
            Journal? journal = await db.Journals
                .Include(j => j.DailyEntries)
                .SingleOrDefaultAsync(j => db.Users.Any(u => u.Id == userId && u.Journal.Id == j.Id));
            return journal;
        }


        public async Task AddJournal(Journal journal)            //Adds a new journal to the db
        {
            db.Journals.Add(journal);
            await db.SaveChangesAsync();
        }

        public async Task<bool> RemoveJournalById(Guid id)
        {
            Journal? journal = await GetJournalById(id);
            if(journal == null) return false;
            db.Journals.Remove(journal);
            await db.SaveChangesAsync();
            return true;
        }

    }
}
