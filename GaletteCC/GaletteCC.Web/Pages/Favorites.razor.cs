using GaletteCC.Web.Models;
using GaletteCC.Web.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System.Text.Json.Nodes;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GaletteCC.Web.Pages
{
    public partial class Favorites
    {
        private FoodRequest food = new FoodRequest();
        private bool validName = true;
        private bool validRefQuantity = true;
        private bool validCalories = true;
        private List<FoodResponse>? favorites;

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

            bool success = await foodService.CreateFoodEntry(food);
            if (success)
            {
                food = new FoodRequest();
                await LoadFavorites();
            }
            else
            {
                await JS.InvokeVoidAsync("alert", "Creation failed, please try again.");
            }
        }

        private async Task DeleteFavorite(Guid foodId)              //Deletes a favorite
        {
            bool success = await foodService.DeleteFood(foodId);
            if (!success) { await JS.InvokeVoidAsync("alert", "Deletion failed, please try again)"); }
            await LoadFavorites();
        }
    }
}
