using Microsoft.AspNetCore.Components;

namespace GaletteCC.Web.Layout
{
    public partial class NavMenu
    {
        [Inject] private NavigationManager nav { get; set; } = default!;

        private int? flashingItem;          //which button is playing the white flash (1 to 5), null when none


        private async Task NavClicked(int item)         //plays the white flash on the clicked button, then navigates to its page
        {
            flashingItem = item;
            await Task.Delay(300);                      //same length as the flash animation in NavMenu.razor.css
            flashingItem = null;

            switch (item)
            {
                case 1:
                    nav.NavigateTo("/");
                    break;
                case 2:
                    nav.NavigateTo("login");
                    break;
                case 3:
                    nav.NavigateTo("cats");
                    break;
                case 4:
                    nav.NavigateTo("journal");
                    break;
                case 5:
                    nav.NavigateTo("food");
                    break;
                default:
                    break;
            }
        }
    }
}
