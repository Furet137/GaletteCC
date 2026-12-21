using System.Net.Http.Json;
using System.Net.Http.Headers;
using Microsoft.JSInterop;

namespace GaletteCC.Web.Services
{

    //Add the DI stuff here
    public class LoginService
    {
        private readonly HttpClient http;
        private readonly ILogger<LoginService> logger;
        private readonly IJSRuntime js;
        public LoginService(HttpClient http, IJSRuntime js, ILogger<LoginService> logger) { this.http = http; this.logger = logger; this.js = js; }

        //Ajouter codes d'erreurs eventuellement
        public async Task<bool> SignUp(string name, string password)                //Cree compte, si succes renvoie JWT sinon renvoie code d'erreur(rien pour l'instant    
        {
            var response = await http.PostAsJsonAsync("auth/signUp", new {name, password }); 

            if (!response.IsSuccessStatusCode) { string error = await response.Content.ReadAsStringAsync() ; logger.LogInformation(error); return false; }  //Afficher code d'erreur si echec

            string token = await response.Content.ReadAsStringAsync() ;

            await js.InvokeVoidAsync("localStorage.setItem", "token", token);

            SetToken(token);            //inscrit token dans le header si succes

            return true;
        }
        public async Task<bool> Login(string name, string password)     //se connecte a un compte deja existant
        {
            var response = await http.PostAsJsonAsync("auth/login", new { name, password });

            if (!response.IsSuccessStatusCode) { string error = await response.Content.ReadAsStringAsync(); logger.LogInformation(error); return false; }  //Afficher code d'erreur si echec

            string token = await response.Content.ReadAsStringAsync();

            await js.InvokeVoidAsync("localStorage.setItem", "token", token);

            SetToken(token);            //inscrit token dans le header si succes

            return true;
        }

        public async Task LoadToken() //loads token when the page refreshes
        {
            string? token = await js.InvokeAsync<string?>("localStorage.getItem", "token");
            if(token != null) { SetToken(token); }
        }

        public void SetToken(string token)      //inscrite token dans le header
        {
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }


    }
}
