using System.Net.Http.Json;
using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;

namespace GaletteCC.Web.Services
{
    public class JournalService
    {
        private readonly HttpClient http;
        private readonly ILogger<JournalService> logger;
        private readonly IJSRuntime js;
        private readonly NavigationManager nav;
        public JournalService(HttpClient http, IJSRuntime js, NavigationManager nav, ILogger<JournalService> logger) { this.http = http; this.logger = logger; this.js = js; this.nav = nav; }

    }
}
