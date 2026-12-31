using GaletteCC.Web.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System.Net;
using System.Net.Http.Json;
using System.Reflection.Metadata.Ecma335;

namespace GaletteCC.Web.Services
{
    //HandleUnauthorized (inherited from AuthorizableService): if the response is a 401, removes the token, goes to the login page and returns true. Otherwise returns false
    public class JournalService : AuthorizableService
    {
        private readonly ILogger<JournalService> logger;
        private readonly AuthService authService;
        public JournalService(HttpClient http, IJSRuntime js, NavigationManager nav, AuthService authService, ILogger<JournalService> logger) : base(http, js, nav) { this.logger = logger; this.authService = authService; }

        public async Task<EntryCreationResponse?> CreateEntry(EntryRequest entry)           //Creates entry inside a dailyentries object
        {
            JsonContent body = JsonContent.Create(entry);
            HttpResponseMessage response = await http.PostAsync($"journal/create-entry/{entry.DailyEntriesId}", body);

            if (await HandleUnauthorized(response)) { return null; } //Inherited mehod checks authorizastion
            if (!response.IsSuccessStatusCode) { return null; }

            EntryCreationResponse? entryCreationResponse = await response.Content.ReadFromJsonAsync<EntryCreationResponse>();
            if(entryCreationResponse == null) { return null; }
            if(entryCreationResponse.AddedRolls) { authService.UpdateUser(entryCreationResponse.User); }

            return entryCreationResponse;
        }

        public async Task<bool> DeleteEntry(Guid entryId, Guid dailyId)           //Deletes an entry, dailyId is the day the entry is in
        {
            HttpResponseMessage response = await http.DeleteAsync($"journal/delete-entry/{dailyId}/{entryId}");

            if(await HandleUnauthorized(response)) { return false; } //method checks authorization

            if (!response.IsSuccessStatusCode) {return false; }

            return true;

        }

        public async Task<DailyEntriesResponse?> GetDailyEntries(DateOnly date)           //Fetches the user's day at this date with its entries, null if it failed
        {
            HttpResponseMessage response = await http.GetAsync($"journal/get-day/{date:yyyy-MM-dd}");

            if (await HandleUnauthorized(response)) { return null; }
            if (!response.IsSuccessStatusCode) { return null; }
            DailyEntriesResponse? day = await response.Content.ReadFromJsonAsync<DailyEntriesResponse>();
            return day;
        }

        public async Task<bool> CreateDailyEntries(DateOnly date)           //adds a new day to the journal
        {
            HttpResponseMessage response = await http.PostAsync($"journal/create-day/{date:yyyy-MM-dd}", null);
            if (await HandleUnauthorized(response)) { return false; }
            if (!response.IsSuccessStatusCode) { return false; }
            return true;
        }


        public async Task<JournalResponse?> GetJournal()                     //Fetches journal containing list of dailyentries from the backend
        {
            HttpResponseMessage response = await http.GetAsync("journal/get-journal");
            if(await HandleUnauthorized(response)) { return null; }
            if(!response.IsSuccessStatusCode) { return null; }
            JournalResponse? j = await response.Content.ReadFromJsonAsync<JournalResponse>();
            return j;
        }

    }
}
