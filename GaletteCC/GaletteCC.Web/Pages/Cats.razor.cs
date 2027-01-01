using System.Globalization;
using GaletteCC.Web.Models;
using GaletteCC.Web.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace GaletteCC.Web.Pages
{
    public partial class Cats
    {
        [Inject] private CatService catService { get; set; } = default!;
        [Inject] private AuthService authService { get; set; } = default!;
        [Inject] private IJSRuntime js { get; set; } = default!;



        private List<CatResponse> cats = new List<CatResponse>();
        private List<UserCatResponse> userCats = new List<UserCatResponse>();

        private UserResponse? user;
        private Dictionary<int, UserCatResponse> unlocks = new Dictionary<int, UserCatResponse>();
        private CatResponse? RollResult = new CatResponse();

        private CatResponse? DisplayCat;
        protected override async Task OnInitializedAsync()
        {
            await LoadPage();
        }

        private async Task LoadPage()           //Page refresh/loading logic
        {
            await LoadCats();
            await LoadUserCats();
            user = await authService.GetUser();
        }

        private async Task LoadCats()           //loads the cat catalogue
        {
            List<CatResponse>? temp = await catService.GetCats();
            if (temp == null){ await js.InvokeVoidAsync("alert", "Failed to fetch catalogue of cats please try again or refresh page"); return; }
            cats = temp;
        }

        private string GetColourFromRarity(int rarity) //colour associated to rarity, empty if the rarity isnt one of the 4 (those cats are ignored by the page)
        {
            switch(rarity)
            {
                case 1:
                    return "gold";
                case 2:
                    return "purple";
                case 3:
                    return "blue";
                case 4:
                    return "green";
                default:
                    return "";
            }
        }
        private string GetNameFromRarity(int rarity)            //name associated to rarity, empty if the rarity isnt one of the 4 (those cats are ignored by the page)
        {
            switch (rarity)
            {
                case 1:
                    return "legendary";
                case 2:
                    return "epic";
                case 3:
                    return "rare";
                case 4:
                    return "common";
                default:
                    return "";
            }
        }



        private async Task LoadUserCats()       //loads user cats
        {
            List<UserCatResponse>? temp = await catService.GetUserCats();
            if (temp == null) { await js.InvokeVoidAsync("alert", "Failed to fetch catalogue of cats please try again or refresh page"); return; }
            unlocks.Clear();            //emptied first so reloading the page doesnt add the same cats twice
            foreach(var cat in temp)
            {
                unlocks[cat.CatId] = cat;
            }
            userCats = temp;    
        }

        private string GetImage(CatResponse cat)                //builds path string to cat image 
        {
            string s = "Images/Cats/" + cat.Name + ".png";
            return s;
        }
        private bool GrayOutImage(CatResponse cat)     //If cat is not unlocked, image is greyed         
        {
            if (unlocks.ContainsKey(cat.Id)) { return false; }
            return true;
        }

        private int GetWeight(int rarity)           //same weights as Cat.Weight() in the API, keep both in sync
        {
            switch (rarity)
            {
                case 1:
                    return 1;
                case 2:
                    return 2;
                case 3:
                    return 3;
                case 4:
                    return 4;
                default:
                    return 0;
            }
        }

        private int GetTotalWeight()                //sum of every cat's weight, same total the API rolls against
        {
            int total = 0;
            foreach (CatResponse c in cats)
            {
                total += GetWeight(c.Rarity);
            }
            return total;
        }

        private string FormatChance(int weight)     //turns a weight into a percentage string like "4.3%"
        {
            int total = GetTotalWeight();
            if (total == 0) { return ""; }
            double percent = 100.0 * weight / total;
            return percent.ToString("0.#", CultureInfo.InvariantCulture) + "%";
        }

        private string GetSectionChance(int rarity) //chance to roll any cat of this rarity
        {
            int weight = 0;
            foreach (CatResponse c in cats)
            {
                if (c.Rarity == rarity) { weight += GetWeight(c.Rarity); }
            }
            return FormatChance(weight);
        }

        private string GetCatChance(CatResponse cat)    //chance to roll this specific cat
        {
            return FormatChance(GetWeight(cat.Rarity));
        }


        private async Task<bool> RollCat()            //Tries to roll a random cat, returns true if the animation should start
        {
            RollResponse? result = await catService.RollCat();
            if(result == null) { await js.InvokeVoidAsync("alert", "Failed to roll please try again"); return false; }

            if (!result.IsSuccess) { await js.InvokeVoidAsync("alert", "You dont have any rolls left"); return false; }

            RollResult = result.Cat;
            return true;
        }

        private void SelectDisplayCat(CatResponse cat)
        {
            DisplayCat = cat;
        }

        private int? flashingCatId;             //which catalog card is playing the black flash, null when none
        private bool closingDisplay = false;    //true while the display modal plays its slide out animation

        private async Task CatCardClicked(CatResponse cat)      //plays the flash on the clicked card, then opens it in the display modal
        {
            flashingCatId = cat.Id;
            await Task.Delay(300);                      //same length as the flash animation in Cats.razor.css
            flashingCatId = null;
            SelectDisplayCat(cat);
        }

        private async Task CloseDisplayCat()            //plays the slide out animation, then removes the modal so its ready for the next click
        {
            if (closingDisplay) { return; }             //already closing, ignore extra clicks
            closingDisplay = true;
            await Task.Delay(300);                      //same length as the slide-out animation in Cats.razor.css
            DisplayCat = null;
            closingDisplay = false;
        }

        //Roll animation: a sideways reel of random cats that slows down and lands on the rolled cat, then the result modal
        private bool showRollModal = false;
        private bool showResultModal = false;
        private bool rolling = false;               //blocks the roll button while a roll is in progress

        private List<CatResponse> reel = new List<CatResponse>();
        private double reelOffset = 0;              //how far the reel has scrolled, in px

        private const int ReelItemWidth = 140;      //px, width of one slot in the reel (must match .reel-item in Cats.razor.css)
        private const int ReelViewWidth = 700;      //px, width of the visible window (must match .reel-window in Cats.razor.css)
        private const int ReelLength = 45;          //how many cats are in the reel
        private const int WinnerIndex = 38;         //where the rolled cat is placed in the reel

        private async Task OnRollClicked()          //Roll button: rolls, then plays the animation and shows the result
        {
            if (rolling) { return; }
            rolling = true;

            bool start = await RollCat();
            if (!start) { rolling = false; return; }

            BuildReel();
            showRollModal = true;
            StateHasChanged();

            await AnimateReel();
            await Task.Delay(700);                  //small pause on the winner before the result

            showRollModal = false;
            showResultModal = true;
            rolling = false;
        }

        private void BuildReel()            //fills the reel with random cats and puts the rolled cat at WinnerIndex
        {
            List<CatResponse> pool = cats.Where(c => c.Rarity >= 1 && c.Rarity <= 4).ToList();
            reel = new List<CatResponse>();

            for (int i = 0; i < ReelLength; i++)
            {
                if (pool.Count == 0) { reel.Add(RollResult!); }
                else { reel.Add(pool[Random.Shared.Next(pool.Count)]); }
            }

            reel[WinnerIndex] = RollResult!;
            reelOffset = 0;
        }

        private async Task AnimateReel()            //scrolls the reel, slowing down until the winner is in the center
        {
            double center = WinnerIndex * ReelItemWidth + ReelItemWidth / 2.0 - ReelViewWidth / 2.0;      //offset where the winner is exactly centered
            double jitter = (Random.Shared.NextDouble() - 0.5) * ReelItemWidth * 0.6;                   //lands a bit off center first, so it doesnt look robotic
            double end = center + jitter;

            await Animate(0, end, 5000, 4);         //the long spin, slows down strongly at the end
            await Animate(end, center, 400, 2);     //then settles exactly on the winner
        }

        private async Task Animate(double from, double to, double durationMs, double easePower)        //moves reelOffset from one value to another over time, redrawing each frame
        {
            DateTime start = DateTime.Now;
            while (true)
            {
                double t = (DateTime.Now - start).TotalMilliseconds / durationMs;
                if (t >= 1) { break; }

                double eased = 1 - Math.Pow(1 - t, easePower);      //fast at first, slower and slower towards the end
                reelOffset = from + (to - from) * eased;
                StateHasChanged();
                await Task.Delay(16);               //about 60 frames per second
            }
            reelOffset = to;
            StateHasChanged();
        }

        private string ReelStripStyle()             //moves the whole strip to the left by the current offset
        {
            return "transform: translateX(" + (-reelOffset).ToString("0.##", CultureInfo.InvariantCulture) + "px);";
        }

        private string ReelItemStyle(int index)     //bigger and more opaque near the center, smaller and faded at the edges
        {
            double itemCenter = index * ReelItemWidth + ReelItemWidth / 2.0 - reelOffset;
            double distance = Math.Abs(itemCenter - ReelViewWidth / 2.0) / (ReelViewWidth / 2.0);      //0 at the center, 1 at the edge
            if (distance > 1) { distance = 1; }

            double scale = 1.3 - 0.65 * distance;
            double opacity = 1 - 0.9 * distance;
            return "transform: scale(" + scale.ToString("0.###", CultureInfo.InvariantCulture) + "); opacity: " + opacity.ToString("0.###", CultureInfo.InvariantCulture) + ";";
        }

        private string BeamScale(int rarity)        //rarer cats get bigger beams in the result (1 = legendary = biggest, 4 = common = smallest)
        {
            double scale = 1 + 0.3 * (5 - rarity);
            return scale.ToString("0.##", CultureInfo.InvariantCulture);
        }

        private async Task CloseResult()            //closes the result and refreshes the lists
        {
            showResultModal = false;
            await LoadPage();
        }


    }
}
