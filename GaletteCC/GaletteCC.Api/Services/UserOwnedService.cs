namespace GaletteCC.Api.Services
{
    public abstract class UserOwnedService            //Base for every service that receives object ids and must check they belong to the user
    {
        protected readonly FoodRepository foodRepo;
        protected readonly DailyEntriesRepository dailyEntriesRepo;
        protected readonly EntryRepository entryRepo;

        protected UserOwnedService(FoodRepository foodRepo, DailyEntriesRepository dailyEntriesRepo, EntryRepository entryRepo) { this.foodRepo = foodRepo; this.dailyEntriesRepo = dailyEntriesRepo; this.entryRepo = entryRepo; }


        //Finds the object of type T with this id among the user's own things. Returns null if it doesnt exist OR belongs to someone else
        //dailyEntriesId is only needed for an Entry: the day it is in, so only that day is searched
        protected async Task<T?> FindUserObject<T>(Guid userId, Guid id, Guid? dailyEntriesId = null) where T : class
        {
            object? found;

            if (typeof(T) == typeof(Food)) { found = await foodRepo.GetUserFood(userId, id); }
            else if (typeof(T) == typeof(DailyEntries)) { found = await dailyEntriesRepo.GetUserDailyEntries(userId, id); }
            else if (typeof(T) == typeof(Entry))
            {
                if (dailyEntriesId == null) { throw new ArgumentNullException(nameof(dailyEntriesId), "The day's id is needed to find an entry"); }
                found = await entryRepo.GetUserEntry(userId, dailyEntriesId.Value, id);
            }
            else { throw new NotSupportedException($"FindUserObject doesnt know how to find a {typeof(T).Name}"); }

            return (T?)found;
        }
    }
}
