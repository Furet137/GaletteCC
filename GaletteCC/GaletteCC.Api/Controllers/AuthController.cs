using Azure.Core;
using Microsoft.AspNetCore.Mvc;

namespace GaletteCC.Api.Controllers
{
    [Route("auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthService auth;
        private readonly ILogger<AuthController> lg;

        public AuthController(AuthService authService, ILogger<AuthController> logger) { auth = authService; lg= logger;  }



        [HttpPost("signup")]
        public async Task<IActionResult> SignUp(LoginRequest signUp)
        {
            bool response = false;
            try
            {
                response = await auth.CreateUser(signUp.Name, signUp.Password);

            }catch(Exception e)
            {
                lg.LogWarning(e.GetBaseException().Message);
            }
            if (!response) { return BadRequest(); }     //if user wasnt created
            return await Login(new LoginRequest { Name = signUp.Name, Password = signUp.Password }); //else just go through regular login process
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest login)
        {
            string? token = null;
            try
            {
                token = await auth.Login(login.Name, login.Password);           //obtain token
            }catch(Exception e)
            {
                lg.LogWarning(e.GetBaseException().Message);
            }
            if (token != null) { return Ok(token); }     //if token is fine return Ok
            return BadRequest();            //if not badrequest
        }


    }
}
