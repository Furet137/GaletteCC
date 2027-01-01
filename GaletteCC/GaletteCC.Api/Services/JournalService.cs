namespace GaletteCC.Api.Services
{
    public class JournalService : UserOwnedService
    {
        private readonly JournalRepository repo;
        private readonly ILogger<JournalService> lg;
        private readonly FoodService foodService;
        private readonly UserRepository userRepo;

        public JournalService(JournalRepository journalRepo, EntryRepository entryRepo, DailyEntriesRepository dailyEntriesRepo, FoodRepository foodRepo, FoodService foodService, UserRepository userRepo, ILogger<JournalService> logger) : base(foodRepo, dailyEntriesRepo, entryRepo) { repo = journalRepo; this.foodService = foodService; this.userRepo = userRepo; lg = logger; }

        public async Task<EntryCreationResponse?> CreateEntry(Guid userId, Guid dailyEntriesId, EntryRequest entryRequest)         //Adds a new food entry, returns false if the day isnt in the user's journal
        {
            User? user = await userRepo.GetUserById(userId);
            if (user == null) { return null; }

            DailyEntries? day = await FindUserObject<DailyEntries>(userId, dailyEntriesId);
            if (day == null) { lg.LogInformation("Day not found in the user's journal"); return null; }

            if (entryRequest.Food != null)          //with a food, its reference quantity and the entry's quantity both have to be above 0 (FillFromFood divides by RefQuantity)
            {
                if (entryRequest.Food.RefQuantity <= 0 || entryRequest.Quantity <= 0) { return null; }
            }
            entryRequest.FillFromFood();            //does the cross product and fills for every macro and the calories, does nothing if food is null(macros and calories keep arbitrary values)
            if (entryRequest.Calories <= 0) { return null; }     //Ensures entries are created with a valid calorie amount
            if (entryRequest.Protein < 0 || entryRequest.Carbs < 0 || entryRequest.Fats < 0) { return null; }      //macros can be 0 but never negative
            Entry entry = entryRequest.ToEntry(day.Id);     //transforms dto to model

            await entryRepo.AddEntry(entry);
            await dailyEntriesRepo.AddToTotals(day.Id, entry.Calories, entry.Protein ?? 0, entry.CarboHydrates ?? 0, entry.Fats ?? 0);            //keeps the day's stored totals up to date
            FoodResponse? foodResponse = null;
            if (entry.Food != null)
            {
                foodResponse = new FoodResponse
                {
                    Id = entry.Food.Id,
                    Name = entry.Food.Name,
                    Protein = entry.Food.Protein,
                    Carbs = entry.Food.CarboHydrates,
                    Fats = entry.Food.Fats,
                    RefQuantity = entry.Food.RefQuantity,
                    Calories = entry.Food.Calories
                };
            }

            EntryResponse entryResponse = new EntryResponse()
            {
                Id = entry.Id,
                Quantity = entry.Quantity,
                Calories = entry.Calories,
                Protein = entry.Protein,
                Carbs = entry.CarboHydrates,
                Fats = entry.Fats,
                Food = foodResponse
            };

            UserResponse userResponse = new UserResponse { Id = user.Id, Name = user.Name, LastEntry = user.LastEntry , Rolls = user.Rolls};
            EntryCreationResponse response = new EntryCreationResponse { Entry = entryResponse, User = userResponse }; 

            if(user.LastEntry < DateOnly.FromDateTime(DateTime.Now)) { user.Rolls += 2; user.LastEntry = DateOnly.FromDateTime(DateTime.Now); response.AddedRolls = true; }
            await userRepo.Save();


            return response;
        }

        public async Task<bool> DeleteEntry(Guid user, Guid dailyEntriesId, Guid entryId)     //Deletes an entry, returns false if it isnt in that day of the user's journal
        {
            Entry? entry = await FindUserObject<Entry>(user, entryId, dailyEntriesId);
            if (entry == null) { lg.LogInformation("Entry not found in the user's journal"); return false; }

            bool success = await entryRepo.RemoveEntryById(entry.Id);
            if (!success) { lg.LogInformation("Entry couldnt be deleted"); return false; }

            await dailyEntriesRepo.AddToTotals(entry.DailyEntriesId, -entry.Calories, -(entry.Protein ?? 0), -(entry.CarboHydrates ?? 0), -(entry.Fats ?? 0));            //keeps the day's stored totals up to date
            return true;
        }


        public async Task<DailyEntriesResponse?> GetDailyEntries(Guid user, DateOnly date)                          //Returns a single day of the user's journal with all entries, creates it if it doesnt exist yet. Null if the user has no journal
        {
            Journal? journal = await repo.GetJournalByUser(user);
            if (journal == null) { lg.LogInformation("User has no journal"); return null; }

            DailyEntries? dailyEntries = await dailyEntriesRepo.GetDailyEntriesByJournalDate(journal.Id, date);
            if (dailyEntries == null)
            {
                dailyEntries = new DailyEntries { JournalId = journal.Id, Date = date };
                await dailyEntriesRepo.AddDailyEntries(dailyEntries);
            }

            return ToDailyEntriesResponse(dailyEntries);
        }

        public async Task<bool> CreateDailyEntries(Guid user, DateOnly date)        //Adds a new day to the user's journal(every total is initially 0)
        {
            Journal? j = await repo.GetJournalByUser(user);
            if(j == null) { return false; }
            DailyEntries d = new DailyEntries { Date = date , JournalId = j.Id};
            bool added = await dailyEntriesRepo.AddDailyEntries(d);         //false if that day already exists
            return added;
        }               


        public async Task<JournalResponse> GetJournal(Guid user)                    //Returns a journal with daily entries (no entries inside each one just the date )
        {
            Journal? journal = await repo.GetJournalWithDatesByUser(user);
            if (journal == null) { return new JournalResponse(); }

            JournalResponse response = new JournalResponse { Id = journal.Id };
            foreach (DailyEntries day in journal.DailyEntries)
            {
                response.DailyEntries.Add(ToDailyEntriesResponse(day));
            }

            return response;
        }


        private DailyEntriesResponse ToDailyEntriesResponse(DailyEntries day)          //Copies a day and its entries into DTOs (no link back to the journal)
        {
            DailyEntriesResponse response = new DailyEntriesResponse
            {
                Id = day.Id,
                Date = day.Date,
                TotalCalories = day.TotalCalories,
                TotalProtein = day.TotalProtein,
                TotalCarbs = day.TotalCarboHydrates,
                TotalFats = day.TotalFats
            };

            foreach (Entry entry in day.Entries)
            {
                FoodResponse? food = null;
                if (entry.Food != null)
                {
                    food = new FoodResponse
                    {
                        Id = entry.Food.Id,
                        Name = entry.Food.Name,
                        Protein = entry.Food.Protein,
                        Carbs = entry.Food.CarboHydrates,
                        Fats = entry.Food.Fats,
                        RefQuantity = entry.Food.RefQuantity,
                        Calories = entry.Food.Calories
                    };
                }

                response.Entries.Add(new EntryResponse
                {
                    Id = entry.Id,
                    Quantity = entry.Quantity,
                    Calories = entry.Calories,
                    Protein = entry.Protein,
                    Carbs = entry.CarboHydrates,
                    Fats = entry.Fats,
                    Food = food
                });
            }

            return response;
        }

    }
}
