using System.Net;
using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using GaletteCC.Web.Models;
using System.Net.Http.Json;

namespace GaletteCC.Web.Services
{
    public class FoodService
    {
        private readonly HttpClient http;
        private readonly ILogger<FoodService> logger;
        private readonly IJSRuntime js;
        private readonly NavigationManager nav;
        public FoodService(HttpClient http, IJSRuntime js, NavigationManager nav, ILogger<FoodService> logger) { this.http = http; this.logger = logger; this.js = js; this.nav = nav; }




        public async Task<bool> CreateFoodEntry(FoodRequest req)
        {
            JsonContent body = JsonContent.Create(req);
            HttpResponseMessage response = await http.PostAsync("food/create", body);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                await js.InvokeVoidAsync("localStorage.removeItem", "token");
                nav.NavigateTo("/login");
                return false;
            }
            if (!response.IsSuccessStatusCode) { return false; }
            return true;
        }

        public async Task<List<FoodResponse>?> GetFavorites()                   //Fetches the list of favorite foods associated to user
        {
            HttpResponseMessage response = await http.GetAsync("food/get-favorites");

            if(response.StatusCode == HttpStatusCode.Unauthorized)
            {
                await js.InvokeVoidAsync("localStorage.removeItem", "token");
                nav.NavigateTo("/login");
                return null;
            }
            List<FoodResponse>? foods = await response.Content.ReadFromJsonAsync<List<FoodResponse>>();

            return foods;
        }

        public async Task<bool> DeleteFood(Guid foodId)
        {
            HttpResponseMessage response = await http.DeleteAsync($"food/delete/{foodId}");

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                await js.InvokeVoidAsync("localStorage.removeItem", "token");
                nav.NavigateTo("/login");
                return false;
            }
            if (response.IsSuccessStatusCode) { return true; }
            return false;
        }


    }
}
