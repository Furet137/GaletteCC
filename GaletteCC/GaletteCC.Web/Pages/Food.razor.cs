using GaletteCC.Web.Models;
using GaletteCC.Web.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System.Text.Json.Nodes;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GaletteCC.Web.Pages
{
    public partial class Food
    {
        private FoodRequest food = new FoodRequest();
        private bool validName = true;
        private bool validRefQuantity = true;
        private bool validCalories = true;
        private bool validProtein = true;
        private bool validCarbs = true;
        private bool validFats = true;
        private List<FoodResponse>? favorites;
        private bool showFoodModal = false;

        [Inject] private FoodService foodService { get; set; } = default!;
        [Inject] private IJSRuntime JS { get; set; } = default!;

        protected override async Task OnInitializedAsync()              //Runs on page reload
        {
            await LoadFavorites();
        }

        private async Task LoadFavorites()                  //Loads favorite foods
        {
            favorites = await foodService.GetFavorites();
            if (favorites == null) { favorites = new List<FoodResponse>(); }
        }

        private async Task CreateFood()             //Creates food
        {
            if (string.IsNullOrEmpty(food.Name)) { validName = false; return; }else { validName = true; }           //Fields verifications
            if(food.RefQuantity <= 0) {  validRefQuantity = false; return; } else { validRefQuantity = true; }
            if(food.Calories <= 0) { validCalories = false;return; } else { validCalories = true; }
            if(food.Protein < 0) { validProtein = false; return; } else { validProtein = true; }          //macros can be 0 but never negative
            if(food.Carbs < 0) { validCarbs = false; return; } else { validCarbs = true; }
            if(food.Fats < 0) { validFats = false; return; } else { validFats = true; }

            bool success = await foodService.CreateFoodEntry(food);
            if (success)
            {
                food = new FoodRequest();
                showFoodModal = false;
                await LoadFavorites();
            }
            else
            {
                await JS.InvokeVoidAsync("alert", "Creation failed, please try again.");
            }
        }

        private void OpenFoodModal()                //opens the new food form empty, with no red fields left over from last time
        {
            food = new FoodRequest();
            validName = true;
            validRefQuantity = true;
            validCalories = true;
            validProtein = true;
            validCarbs = true;
            validFats = true;
            showFoodModal = true;
        }

        private async Task DeleteFavorite(Guid foodId)              //Deletes a favorite
        {
            bool success = await foodService.DeleteFood(foodId);
            if (!success) { await JS.InvokeVoidAsync("alert", "Deletion failed, please try again)"); }
            await LoadFavorites();
        }
    }
}
