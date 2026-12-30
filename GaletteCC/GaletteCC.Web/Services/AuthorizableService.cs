using System.Net;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace GaletteCC.Web.Services
{
    public abstract class AuthorizableService            //Base for every service that calls [Authorize] endpoints
    {
        protected readonly HttpClient http;
        protected readonly IJSRuntime js;
        protected readonly NavigationManager nav;

        protected AuthorizableService(HttpClient http, IJSRuntime js, NavigationManager nav) { this.http = http; this.js = js; this.nav = nav; }


        protected async Task<bool> HandleUnauthorized(HttpResponseMessage response)          //If the token is missing or expired: removes it, goes to the login page and returns true
        {
            if (response.StatusCode != HttpStatusCode.Unauthorized) { return false; }

            await js.InvokeVoidAsync("localStorage.removeItem", "token");
            nav.NavigateTo("/login");
            return true;
        }
    }
}
