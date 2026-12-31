using GaletteCC.Web.Services;
using Microsoft.AspNetCore.Components;

namespace GaletteCC.Web.Pages
{
    public partial class Login
    {
        private string name = "";
        private string password = "";
        private bool nameLoginFailed = false;
        private bool passwordLoginFailed = false;


        [Inject] private AuthService auth { get; set; } = default!;
        [Inject] private NavigationManager nav { get; set; } = default!;


        private async Task LoginClick()
        {
            if(!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(password))
            {
                var response = await(auth.Login(name, password));
                if (response)
                {
                    nav.NavigateTo("/home");
                }
                else
                {
                    nameLoginFailed = true;
                    passwordLoginFailed = true;
                }
            }
            if (string.IsNullOrEmpty(name))
            {
                nameLoginFailed = true;
            }
            if (string.IsNullOrEmpty(password))
            {
                passwordLoginFailed = true;
            }
        }

        private void NavSignUp()
        {
            nav.NavigateTo("/signup");
        }
    }
}
