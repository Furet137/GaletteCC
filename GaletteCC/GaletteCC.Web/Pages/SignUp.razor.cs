using GaletteCC.Web.Services;
using Microsoft.AspNetCore.Components;

namespace GaletteCC.Web.Pages
{
    public partial class SignUp
    {
        private string name = "";
        private string password = "";

        private bool nameFailed = false;
        private bool passwordFailed = false;

        [Inject] private AuthService auth { get; set; } = default!;
        [Inject] private NavigationManager nav { get; set; } = default!;


        private async Task SignUpClick()
        {
            if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(password))
            {
                var response = await (auth.SignUp(name, password));
                if (response)
                {
                    //go to home page or wtv 
                    Console.WriteLine("Successsss");
                }
                else
                {
                    nameFailed = true;
                    passwordFailed = true;
                }
            }
            if (string.IsNullOrEmpty(name))
            {
                nameFailed = true;
            }
            if (string.IsNullOrEmpty(password))
            {
                passwordFailed = true;
            }
        }

        private void NavLogin()
        {
            nav.NavigateTo("/login");
        }

    }
}
