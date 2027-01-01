using System.Net.Http.Json;
using System.Net.Http.Headers;
using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using GaletteCC.Web.Models;
using Microsoft.Extensions.Logging.Abstractions;

namespace GaletteCC.Web.Services
{

    public class AuthService : AuthorizableService
    {
        private readonly ILogger<AuthService> logger;
        private UserResponse? user;         //cached logged in user, cleared on login/signup so it never holds the previous user
        public AuthService(HttpClient http, IJSRuntime js, NavigationManager nav, ILogger<AuthService> logger) : base(http, js, nav) { this.logger = logger; }

        public event Func<Task>? UserChanged;


        public async Task<UserResponse?> GetUser()          //returns the cached user, or fetches it from the backend if it isnt loaded yet. null if something errors or unauthorized
        {
            if (user != null) { return user; }      //quick cache access

            HttpResponseMessage response = await http.GetAsync("auth/get-user");
            if (!response.IsSuccessStatusCode) { return null; }

            user = await response.Content.ReadFromJsonAsync<UserResponse>();
            UserChanged?.Invoke();
            return user;
        }

        public void UpdateUser(UserResponse user)           //updates the user's values (like another service uodated it in the backend so when receiving response it makes sure to keep frontend up to date)
        {
            this.user = user;
        }

        //Ajouter codes d'erreurs eventuellement
        public async Task<bool> SignUp(string name, string password)                //Cree compte, si succes renvoie JWT sinon renvoie code d'erreur(rien pour l'instant    
        {
            var response = await http.PostAsJsonAsync("auth/signup", new {name, password }); 

            if (!response.IsSuccessStatusCode) { string error = await response.Content.ReadAsStringAsync() ; logger.LogInformation(error); return false; }  //Afficher code d'erreur si echec

            string token = await response.Content.ReadAsStringAsync() ;

            await js.InvokeVoidAsync("localStorage.setItem", "token", token);

            SetToken(token);            //inscrit token dans le header si succes
            user = null;            //new account logged in, forget the cached user

            return true;
        }
        public async Task<bool> Login(string name, string password)     //se connecte a un compte deja existant
        {
            var response = await http.PostAsJsonAsync("auth/login", new { name, password });

            if (!response.IsSuccessStatusCode) { string error = await response.Content.ReadAsStringAsync(); logger.LogInformation(error); return false; }  //Afficher code d'erreur si echec

            string token = await response.Content.ReadAsStringAsync();

            await js.InvokeVoidAsync("localStorage.setItem", "token", token);

            SetToken(token);            //inscrit token dans le header si succes
            user = null;            //new account logged in, forget the cached user

            return true;
        }

        public async Task LoadToken() //loads token when the page refreshes
        {
            string? token = await js.InvokeAsync<string?>("localStorage.getItem", "token");
            if(token != null) { SetToken(token); }
        }

        private void SetToken(string token)      //inscrite token dans le header
        {
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }



        public async Task<bool> Disconnect()            //disconnects a user
        {
            await js.InvokeVoidAsync("localStorage.removeItem", "token");
            user = null;
            http.DefaultRequestHeaders.Authorization = null;
            UserChanged?.Invoke();
            return true;
        }

    }
}
