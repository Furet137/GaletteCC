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


        public async Task<bool> CreateUser(string name, string password)            //Cree l'utilisateur dans la Db s'il n'existe pas deja sinon renvoie faux
        {
            User? user = await repo.GetUserByName(name);
            if (user != null) { lg.LogWarning("User already exists in the dbContext,either name already taken or account already created");return false; }

            user = new User() { Name = name, PasswordHash = "" };

            user.PasswordHash = hasher.HashPassword(user, password);

            await repo.AddUser(user);

            return true;
        }

        public async Task<string?> Login(string name, string password)          //renvoie null sans info supplementaire mis a part les logs
        {
            User? user = await repo.GetUserByName(name);
            if(user == null) { lg.LogInformation($"User : {user} wasnt found "); return null; }         //verifie si ce nom existe
            if (!CheckPassword(password, user)) { lg.LogInformation($"The password  : {password} was incorrect for user  : {user}"); return null; }   //verifie si mot de passe est valide

            string token = GenerateJWT(user);


            return token;
        }

        private bool CheckPassword(string password, User user)
        {

            return hasher.VerifyHashedPassword(user, user.PasswordHash, password) != PasswordVerificationResult.Failed;
        }

        private string GenerateJWT(User user)
        {
            SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));   //transsform into keytype the library accepts

            Claim idClaim = new Claim(ClaimTypes.NameIdentifier, user.Id.ToString());           //Claims are user info
            Claim nameClaim = new Claim(ClaimTypes.NameIdentifier, user.Name.ToString());

            List<Claim> claims = new List<Claim>() { idClaim, nameClaim };

            ClaimsIdentity identity = new ClaimsIdentity(claims);                   //all the claims are 1 part of the key

            SecurityTokenDescriptor descriptor = new SecurityTokenDescriptor();
            descriptor.Subject = identity;
            descriptor.Expires = DateTime.UtcNow.AddHours(1);                                               //these are the parts of the JWT
            descriptor.SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            string token = new JsonWebTokenHandler().CreateToken(descriptor);                       //the token itself

            return token;
        }


        public async Task<UserResponse?> GetUser(Guid userId)
        {
            User? user = await repo.GetUserById(userId);

            if(user == null) { return null; }

            UserResponse response = new UserResponse { Id = userId , Name = user.Name, LastEntry = user.LastEntry, Rolls = user.Rolls};
            return response;
        }




    }
}
