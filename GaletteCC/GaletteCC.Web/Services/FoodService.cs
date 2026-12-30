using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using GaletteCC.Web.Models;
using System.Net.Http.Json;

namespace GaletteCC.Web.Services
{
    //HandleUnauthorized (inherited from AuthorizableService): if the response is a 401, removes the token, goes to the login page and returns true. Otherwise returns false
    public class FoodService : AuthorizableService
    {
        private readonly ILogger<FoodService> logger;
        public FoodService(HttpClient http, IJSRuntime js, NavigationManager nav, ILogger<FoodService> logger) : base(http, js, nav) { this.logger = logger; }




        public async Task<bool> CreateFoodEntry(FoodRequest req)          //Creates a new food, returns true if it worked
        {
            JsonContent body = JsonContent.Create(req);
            HttpResponseMessage response = await http.PostAsync("food/create", body);

            if (await HandleUnauthorized(response)) { return false; }
            if (!response.IsSuccessStatusCode) { return false; }
            return true;
        }

        public async Task<List<FoodResponse>?> GetFavorites()                   //Fetches the list of favorite foods associated to user
        {
            HttpResponseMessage response = await http.GetAsync("food/get-favorites");

            if (await HandleUnauthorized(response)) { return null; }
            List<FoodResponse>? foods = await response.Content.ReadFromJsonAsync<List<FoodResponse>>();

            return foods;
        }

        public async Task<bool> DeleteFood(Guid foodId)                   //Deletes the food with the given id, returns true if it worked
        {
            HttpResponseMessage response = await http.DeleteAsync($"food/delete/{foodId}");

            if (await HandleUnauthorized(response)) { return false; }
            if (response.IsSuccessStatusCode) { return true; }
            return false;
        }


    }
}
