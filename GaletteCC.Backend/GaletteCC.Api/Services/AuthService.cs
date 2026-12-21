using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Microsoft.IdentityModel.JsonWebTokens;
using System.Text;

namespace GaletteCC.Api.Services
{
    public class AuthService
    {

        private readonly UserRepository repo;
        private readonly ILogger<AuthService> lg;
        private readonly IConfiguration config;

        private readonly PasswordHasher<User> hasher = new PasswordHasher<User>();
        public AuthService(UserRepository userRepo,IConfiguration config, ILogger<AuthService> logger) { repo = userRepo;this.config = config; lg = logger; }


        public async Task<bool> CreateUser(string name, string password)
        {
            User? user = await repo.GetUserByName(name);
            if (user != null) { lg.LogWarning("User already exists in the dbContext,either name already taken or account already created");return false; }

            user = new User() { Name = name, PasswordHash = "" };

            user.PasswordHash = hasher.HashPassword(user, password);

            await repo.AddUser(user);

            return true;
        }

        private string GenerateJWT(User user)
        {
            SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));



            return "";
        }

    }
}
