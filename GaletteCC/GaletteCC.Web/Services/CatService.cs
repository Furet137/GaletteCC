using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using GaletteCC.Web.Models;
using System.Net.Http.Json;

namespace GaletteCC.Web.Services
{
    //HandleUnauthorized (inherited from AuthorizableService): if the response is a 401, removes the token, goes to the login page and returns true. Otherwise returns false
    public class CatService : AuthorizableService
    {
        private readonly ILogger<CatService> logger;
        private readonly AuthService authService;
        private List<CatResponse>? catList;      //cached because this data never changes
        public CatService(HttpClient http, IJSRuntime js, NavigationManager nav, AuthService authService, ILogger<CatService> logger) : base(http, js, nav) { this.logger = logger; this.authService = authService; }



        public async Task<List<CatResponse>?> GetCats()     //gets list of all cats , uses cache if already loaded
        {
            if(catList != null) { return catList; }     //quick cache access
            HttpResponseMessage response = await http.GetAsync("cat/get-cats");

            if (await HandleUnauthorized(response)) { return null; } //Inherited mehod checks authorizastion

            if (!response.IsSuccessStatusCode) { return null; }

            List<CatResponse>? cats = await response.Content.ReadFromJsonAsync<List<CatResponse>>();
            if(cats != null) catList = cats;
            return cats;
        }

        public async Task<List<UserCatResponse>?> GetUserCats()             //Gets list of cats associated/unlocked by a user
        {
            HttpResponseMessage response = await http.GetAsync("cat/get-usercats");
            if (await HandleUnauthorized(response)) { return null; } //Inherited mehod checks authorizastion
            if(!response.IsSuccessStatusCode) { return null; }

            List<UserCatResponse>? cats = await response.Content.ReadFromJsonAsync<List<UserCatResponse>>();
            return cats;
        }


        public async Task<RollResponse?> RollCat()               //asks backend if can roll if so rolls and sends cat + issuccess true,  if not sends issuccess false , if error null
        {
            HttpResponseMessage response = await http.GetAsync("cat/roll");
            if (await HandleUnauthorized(response)) { return null; } //Inherited mehod checks authorizastion
            if (!response.IsSuccessStatusCode) { return null; }


            RollResponse? rollResponse = await response.Content.ReadFromJsonAsync<RollResponse>();
            if (rollResponse == null) {  return null; }
            authService.UpdateUser(rollResponse.User);      //updates user frontend side
            return rollResponse;
        }
    }
}
