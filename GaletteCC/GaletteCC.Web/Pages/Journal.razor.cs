using GaletteCC.Web.Models;
using GaletteCC.Web.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace GaletteCC.Web.Pages
{
    public partial class Journal
    {
        [Inject] private JournalService journalService { get; set; } = default!;
        [Inject] private FoodService foodService { get; set; } = default!;

        [Inject] private IJSRuntime js { get; set; } = default!;

        private List<FoodResponse>? favorites;
        private JournalResponse? journal;
        private DailyEntriesResponse? day;
        private DateOnly? selectedDay;

        private EntryRequest request = new EntryRequest();

        private Guid? selectedFoodId;
        private FoodResponse? food;


        private string? toast;

        protected override async Task OnInitializedAsync()
        {
            await LoadJournal();
        }

        private async Task LoadJournal()            //loads list of days where an entry was made
        {
            JournalResponse? j = await journalService.GetJournal();
            if(j == null) { await js.InvokeVoidAsync("alert", "Failed to load the days"); journal = null; }
            journal = j;
        }

        private async Task LoadDay(DateOnly date)           //loads a specific day's entries
        {
            DailyEntriesResponse? d = await journalService.GetDailyEntries(date);
            if(d == null) { await js.InvokeVoidAsync("alert", "Failed to load the entries for this day"); day = null; }
            day = d;
        }

        private async Task LoadFavorites()                  //Loads favorite foods
        {
            List<FoodResponse>? foods = await foodService.GetFavorites();
            if (foods == null) { await js.InvokeVoidAsync("alert", "failed to load favorite foods"); favorites = new List<FoodResponse>(); }
            favorites = foods;
        }

        private async Task<bool> AddDayToJournal()            //adds a day to the journal
        {
            if(selectedDay == null) { await js.InvokeVoidAsync("alert", "please select a day"); return false;  }
            bool success = await journalService.CreateDailyEntries((DateOnly)(selectedDay));
            if (!success) { await js.InvokeVoidAsync("alert", "failed to add a day to the journal please try again"); return false; }
            await LoadJournal();
            return true;
        }



        private async Task CreateEntry()                    //creates an entry, either with a food selected or no food selected inwhich case only the calorie ammount and macros matter
        {   
            if(food == null)        //handles empty food entry
            {
                if(request.Calories == 0) { await js.InvokeVoidAsync("alert", "Please fill in the calorie ammount or select a food"); return; }
                request.Quantity = 1;
            }
            EntryCreationResponse? response = await journalService.CreateEntry(request);
            if (response == null) { await js.InvokeVoidAsync("alert", "Failed to create the entry please try again"); return; }
            day!.Entries.Add(response.Entry);
            await LoadJournal();
            await LoadDay(day!.Date);
            if (response.AddedRolls) { Task toastTask = ShowToast("This is your first entry of the day!! Rolls have been added"); }

        }

        private async Task UpdateSelectedFood() //Updates the dropdown's selected food
        {
            if (selectedFoodId != null && favorites != null ) {food = favorites.Where(x => x.Id == selectedFoodId).FirstOrDefault(); }
            else { await js.InvokeVoidAsync("alert", "sumtinWong"); }
            FoodRequest foodRequest = new FoodRequest()
            {
                Name = food!.Name,
                RefQuantity = food.RefQuantity,
                Calories = food.Calories,
                Protein = food.Protein,
                Carbs = food.Carbs,
                Fats = food.Fats
                
            };
            request.Food = foodRequest;
            request.FillFromFood();
        }

        private async Task RemoveSelectedFood()
        {
            selectedFoodId = null;
            food = null;
            request.Food = null;
            request.Quantity = 1;
        }

        private async Task DeleteEntry(Guid entryId)
        {
            bool success = await journalService.DeleteEntry(entryId, day!.Id);

            if (!success) { await js.InvokeVoidAsync("alert", "Failed to delete this entry please try again"); return; }
            selectedEntry = null;
            await LoadJournal();
            await LoadDay(day!.Date);
        }


        //UI state and helpers for the page and its two modals
        private bool showDayModal = false;
        private bool showEntryModal = false;
        private EntryResponse? selectedEntry;

        private async Task SelectDay(DailyEntriesResponse day)         //loads the clicked day and clears the selected entry
        {
            selectedEntry = null;
            await LoadDay(day.Date);
        }

        private async Task OpenEntryModal()             //resets the form for the selected day and opens the modal
        {
            request = new EntryRequest { Quantity = 1, DailyEntriesId = day!.Id };
            selectedFoodId = null;
            food = null;
            await LoadFavorites();
            showEntryModal = true;
        }

        private async Task SubmitDay()
        {
            bool success = await AddDayToJournal();
            if (success) { showDayModal = false; }
        }

        private async Task SubmitEntry()
        {
            await CreateEntry();
            showEntryModal = false;
        }


        private async Task ShowToast(string message)
        {
            toast = message;
            StateHasChanged();
            await Task.Delay(5000);
            toast = null;
            StateHasChanged();
        }
    }
}
