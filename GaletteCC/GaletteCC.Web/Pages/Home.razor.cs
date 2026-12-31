using GaletteCC.Web.Models;
using GaletteCC.Web.Services;
using Microsoft.AspNetCore.Components;

namespace GaletteCC.Web.Pages
{
    public partial class Home
    {
        [Inject] private AuthService auth { get; set; } = default!;
        [Inject] private NavigationManager nav { get; set; } = default!;

        private UserResponse? user { get; set; }
        private bool loaded = false;            //false until GetUser has answered, so the title doesnt flash "new here" for logged in users
        private int? flashingCard;              //which card is playing the white flash (1 to 4), null when none


        protected override async Task OnInitializedAsync()
        {
            user = await auth.GetUser();
            loaded = true;
        }

        private async Task CardClicked(int card)        //plays the white flash on the clicked card, then navigates to its page
        {
            flashingCard = card;
            await Task.Delay(300);                      //same length as the flash animation in Home.razor.css
            flashingCard = null;

            switch (card)
            {
                case 1:
                    NavToLogin();
                    break;
                case 2:
                    NavToCatalogue();
                    break;
                case 3:
                    NavToJournal();
                    break;
                case 4:
                    NavToFood();
                    break;
                default:
                    break;
            }
        }


        private void NavToLogin() 
        {
            nav.NavigateTo("login");
        }
        private void NavToCatalogue()
        {
            nav.NavigateTo("cats");
        }
        private void NavToJournal()
        {
            nav.NavigateTo("journal");
        }
        private void NavToFood()
        {
            nav.NavigateTo("food");
        }

    }
}
