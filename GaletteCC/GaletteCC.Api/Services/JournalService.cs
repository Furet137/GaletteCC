namespace GaletteCC.Api.Services
{
    public class JournalService
    {
        private readonly JournalRepository repo;
        private readonly ILogger<JournalService> lg;
        private readonly FoodService foodService;
        private readonly EntryRepository entryRepo;
        private readonly DailyEntriesRepository dailyEntriesRepo;

        public JournalService(JournalRepository journalRepo, EntryRepository entryRepo, DailyEntriesRepository dailyEntriesRepo, FoodService foodService, ILogger<JournalService> logger) { repo = journalRepo; this.entryRepo = entryRepo; this.dailyEntriesRepo = dailyEntriesRepo; this.foodService = foodService; lg = logger; }

        public async Task<bool> CreateEntry(Guid dailyEntriesId, EntryRequest entryRequest)         //Adds a new food entry
        {   
            Food? food = null;
            int calories = entryRequest.Calories;                   //used as is when there's no food

            if (entryRequest.Food != null)
            {
                food = new Food
                {
                    Name = entryRequest.Food.Name,
                    Protein = entryRequest.Food.Protein,
                    CarboHydrates = entryRequest.Food.Carbs,
                    Fats = entryRequest.Food.Fats,
                    RefQuantity = entryRequest.Food.RefQuantity,
                    Calories = entryRequest.Food.Calories,
                    UserId = null
                };
                calories = CalculateCalories(food, entryRequest.Quantity);
            }

            Entry entry = new Entry
            {
                Quantity = entryRequest.Quantity,
                Food = food,
                Calories = calories,
                DailyEntriesId = dailyEntriesId
            };

            await entryRepo.AddEntry(entry);
            await dailyEntriesRepo.AddToTotalCalories(dailyEntriesId, calories);            //keeps the day's stored total up to date

            return true;
        }

        public async Task DeleteEntry(Guid entryId)
        {
            Entry? entry = await entryRepo.GetEntryById(entryId);
            if (entry == null) { lg.LogInformation("Entry didnt exist in the database"); return; }

            Guid dailyEntriesId = entry.DailyEntriesId;
            int calories = entry.Calories;

            bool success = await entryRepo.RemoveEntryById(entryId);
            if (!success) { lg.LogInformation("Entry couldnt be deleted"); return; }

            await dailyEntriesRepo.AddToTotalCalories(dailyEntriesId, -calories);            //keeps the day's stored total up to date
        }


        public async Task<DailyEntriesResponse> GetDailyEntries(Guid journalId, DateOnly date)                          //Returns a single daily entries object with all entries, creates it if it doesnt exist yet
        {
            DailyEntries? dailyEntries = await dailyEntriesRepo.GetDailyEntriesByJournalDate(journalId, date);
            if (dailyEntries == null)
            {
                dailyEntries = new DailyEntries { JournalId = journalId, Date = date };
                await dailyEntriesRepo.AddDailyEntries(dailyEntries);
            }

            return ToDailyEntriesResponse(dailyEntries);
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
            DailyEntriesResponse response = new DailyEntriesResponse { Id = day.Id, Date = day.Date, TotalCalories = day.TotalCalories };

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
                    Food = food
                });
            }

            return response;
        }


        private int CalculateCalories(Food food, int quantity)          //food calories * quantity eaten / food's reference quantity
        {
            if (food.RefQuantity == 0) { return 0; }
            return (int)Math.Round((double)food.Calories * quantity / food.RefQuantity);
        }
    }
}
