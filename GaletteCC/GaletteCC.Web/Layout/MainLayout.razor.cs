using GaletteCC.Web.Models;
using GaletteCC.Web.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace GaletteCC.Web.Layout
{
    public partial class MainLayout
    {
        [Inject] private AuthService auth { get; set; } = default!;
        [Inject] private NavigationManager nav { get; set; } = default!;
        [Inject] private IJSRuntime js { get; set; } = default!;

        

        private UserResponse? user { get; set; }



        protected override async Task OnInitializedAsync()
        {
            auth.UserChanged += LoadUser;           //subscribes to user changing event
            await LoadUser();
        }

        private async Task LoadUser()       //Reloads the user
        {
            user = await auth.GetUser();
            StateHasChanged();
        }

        private async Task DisconnectUser()
        {
            bool success = await auth.Disconnect();
            if (success) { nav.NavigateTo("/login"); return; }
            await js.InvokeVoidAsync("alert", "Failed to disconnect please try again");
        }

    }
}
