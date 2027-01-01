using GaletteCC.Web.Models;
using GaletteCC.Web.Services;
using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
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
            if (sortedDays.Count > 0) { await SelectDay(sortedDays[CenterIndex()]); }      //opens on the newest day
        }

        private async Task LoadJournal()            //loads list of days where an entry was made
        {
            JournalResponse? j = await journalService.GetJournal();
            if(j == null) { await js.InvokeVoidAsync("alert", "Failed to load the days"); journal = null; }
            journal = j;

            sortedDays = new List<DailyEntriesResponse>();              //days for the scroller, oldest on the left
            if (journal != null) { sortedDays = journal.DailyEntries.OrderBy(d => d.Date).ToList(); }
            if (day != null) { CenterOn(day.Date); }                    //keeps the scroller on the day that was already open
            else { CenterOn(null); }                                    //nothing open yet: newest day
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
                if (request.Calories < 0) { await js.InvokeVoidAsync("alert", "Please enter a non negative amount of calories"); return; }
                if (request.Protein < 0 || request.Carbs < 0 || request.Fats < 0) { await js.InvokeVoidAsync("alert", "Macros cant be negative"); return; }     //macros can be 0 but never negative
                request.Quantity = 1;
            }
            else                    //food selected: the food's reference quantity and the entry's quantity both have to be above 0
            {
                if (request.Food == null || request.Food.RefQuantity <= 0) { await js.InvokeVoidAsync("alert", "This food has an invalid reference quantity"); return; }
                if (request.Quantity <= 0) { await js.InvokeVoidAsync("alert", "Please enter a quantity above 0"); return; }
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

        private Guid? flashingEntryId;          //which entry is playing the blue flash, null when none

        private async Task EntryClicked(EntryResponse entry)        //plays the blue flash on the clicked entry, then selects it
        {
            flashingEntryId = entry.Id;
            await Task.Delay(300);                      //same length as the flash animation in Journal.razor.css
            flashingEntryId = null;
            selectedEntry = entry;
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
            if (success)
            {
                showDayModal = false;
                CenterOn(selectedDay);                                  //moves the scroller to the day that was just added and opens it
                await SelectDay(sortedDays[CenterIndex()]);
            }
        }

        private async Task SubmitEntry()
        {
            await CreateEntry();
            showEntryModal = false;
        }


        //Day scroller: horizontal strip of days that you drag sideways. When you let go it snaps so one day sits
        //exactly in the center, and that day gets loaded. Days get smaller and more transparent away from the center
        private List<DailyEntriesResponse> sortedDays = new List<DailyEntriesResponse>();
        private const int DayItemWidth = 120;       //px, width of one slot in the strip (must match .day-item in Journal.razor.css)
        private double scrollPos = 0;               //px position along the strip that sits in the center of the scroller
        private bool dragging = false;
        private double dragStartX;                  //mouse x when the drag started
        private double dragStartPos;                //scrollPos when the drag started
        private int snapVersion = 0;                //goes up every time a drag or a snap starts, so an older snap animation knows to stop

        private double PosOfIndex(int index)        //position along the strip of the middle of a day's slot
        {
            return index * DayItemWidth + DayItemWidth / 2.0;
        }

        private int CenterIndex()                   //index of the day closest to the center, -1 if there are no days
        {
            if (sortedDays.Count == 0) { return -1; }
            int index = (int)Math.Round((scrollPos - DayItemWidth / 2.0) / DayItemWidth);
            if (index < 0) { index = 0; }
            if (index > sortedDays.Count - 1) { index = sortedDays.Count - 1; }
            return index;
        }

        private void CenterOn(DateOnly? date)       //jumps (no animation) to a date, or to the newest day if the date is null or not in the list
        {
            if (sortedDays.Count == 0) { scrollPos = 0; return; }
            int index = sortedDays.Count - 1;
            if (date != null)
            {
                int found = sortedDays.FindIndex(d => d.Date == date);
                if (found != -1) { index = found; }
            }
            scrollPos = PosOfIndex(index);
        }

        private void DragStart(PointerEventArgs e)      //mouse pressed on the scroller
        {
            if (sortedDays.Count == 0) { return; }
            dragging = true;
            snapVersion++;                              //stops a snap that might still be playing
            dragStartX = e.ClientX;
            dragStartPos = scrollPos;
        }

        private void DragMove(PointerEventArgs e)       //mouse moved: the strip follows the mouse
        {
            if (!dragging) { return; }
            double pos = dragStartPos - (e.ClientX - dragStartX);      //dragging right moves towards older days
            if (pos < PosOfIndex(0)) { pos = PosOfIndex(0); }
            if (pos > PosOfIndex(sortedDays.Count - 1)) { pos = PosOfIndex(sortedDays.Count - 1); }
            scrollPos = pos;
        }

        private async Task DragEnd(PointerEventArgs e)  //mouse released or left the scroller: snap to the closest day, then load it
        {
            if (!dragging) { return; }
            dragging = false;

            int index = CenterIndex();
            bool finished = await SnapTo(index);
            if (!finished) { return; }                  //a new drag started during the snap, that one will load its own day

            if (day == null || day.Id != sortedDays[index].Id) { await SelectDay(sortedDays[index]); }
        }

        private async Task<bool> SnapTo(int index)      //slides scrollPos to a day's exact center, returns false if it got interrupted
        {
            snapVersion++;
            int version = snapVersion;

            double from = scrollPos;
            double to = PosOfIndex(index);
            double durationMs = 200;
            DateTime start = DateTime.Now;

            while (true)
            {
                if (version != snapVersion) { return false; }
                double t = (DateTime.Now - start).TotalMilliseconds / durationMs;
                if (t >= 1) { break; }
                double eased = 1 - Math.Pow(1 - t, 3);          //fast at first, slows down at the end
                scrollPos = from + (to - from) * eased;
                StateHasChanged();
                await Task.Delay(16);
            }
            scrollPos = to;
            StateHasChanged();
            return true;
        }

        private string DayStripStyle()              //moves the strip so scrollPos lands in the center (the strip starts at left: 50%)
        {
            return "transform: translateX(" + (-scrollPos).ToString("0.##", CultureInfo.InvariantCulture) + "px);";
        }

        private string DayItemStyle(int index)      //biggest and fully visible in the center, smaller and more transparent away from it
        {
            double distance = Math.Abs(PosOfIndex(index) - scrollPos) / (DayItemWidth * 3.0);       //0 in the center, 1 three days away
            if (distance > 1) { distance = 1; }

            double scale = 1.25 - 0.6 * distance;
            double opacity = 1 - 0.85 * distance;
            return "transform: scale(" + scale.ToString("0.###", CultureInfo.InvariantCulture) + "); opacity: " + opacity.ToString("0.###", CultureInfo.InvariantCulture) + ";";
        }


        //Date picker: a month calendar in the "add a day" modal. Days already in the journal are greyed out and cant be picked
        private DateOnly calendarMonth = new DateOnly(DateTime.Now.Year, DateTime.Now.Month, 1);       //first day of the month being shown
        private readonly string[] weekdays = new string[] { "Su", "Mo", "Tu", "We", "Th", "Fr", "Sa" };

        private void OpenDayModal()                 //opens the "add a day" modal on today's month with today selected
        {
            selectedDay = Today();
            if (DayAlreadyAdded(Today())) { selectedDay = null; }      //today is already in the journal, nothing selected
            calendarMonth = new DateOnly(Today().Year, Today().Month, 1);
            showDayModal = true;
        }

        private DateOnly Today()
        {
            return DateOnly.FromDateTime(DateTime.Now);
        }

        private void PreviousMonth()
        {
            calendarMonth = calendarMonth.AddMonths(-1);
        }

        private void NextMonth()
        {
            calendarMonth = calendarMonth.AddMonths(1);
        }

        private List<DateOnly?> CalendarCells()     //the cells of the month grid: empty cells (null) until the first day lands on its weekday, then every day of the month
        {
            List<DateOnly?> cells = new List<DateOnly?>();
            int emptyCells = (int)calendarMonth.DayOfWeek;          //Sunday = 0, so a month starting on Wednesday gets 3 empty cells
            for (int i = 0; i < emptyCells; i++)
            {
                cells.Add(null);
            }

            int daysInMonth = DateTime.DaysInMonth(calendarMonth.Year, calendarMonth.Month);
            for (int day = 1; day <= daysInMonth; day++)
            {
                cells.Add(new DateOnly(calendarMonth.Year, calendarMonth.Month, day));
            }
            return cells;
        }

        private bool DayAlreadyAdded(DateOnly date)         //true if this date is already a day in the journal
        {
            foreach (DailyEntriesResponse d in sortedDays)
            {
                if (d.Date == date) { return true; }
            }
            return false;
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
