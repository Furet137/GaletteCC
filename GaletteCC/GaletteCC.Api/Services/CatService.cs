using Microsoft.IdentityModel.Tokens.Configuration;

namespace GaletteCC.Api.Services
{
    public class CatService
    {
        private readonly CatRepository catRepo;
        private readonly UserCatRepository userCatRepo;
        private readonly UserRepository userRepo;
        private readonly ILogger<CatService> lg;

        public CatService(CatRepository catRepo, UserCatRepository userCatRepo, UserRepository userRepo, ILogger<CatService> logger) { this.catRepo = catRepo; this.userCatRepo = userCatRepo; this.userRepo = userRepo; lg = logger; }




        public async Task<List<Cat>> GetCats()          //list of cats
        {
            List<Cat> cats = await catRepo.GetAllCats();
            return cats;
        }


        public async Task<List<UserCat>> GetUserCats(Guid userId)       //list of user's cats
        {
            List<UserCat> cats = await userCatRepo.GetUserCats(userId);
            return cats;
        }


        public async Task<RollResponse?> RollCat(Guid userId)        //Checks userrolls if >0 then rolls a random cat and adds it to the user's colleciton, duplicates stack, sends back null for error, issuccess =false for no rolls else true           
        {
            User? user = await userRepo.GetUserById(userId);            ///get user
            if (user == null) { return null; }
            if(user.Rolls == 0) { return new RollResponse(); }          //checks fi user still has any rolls left if not returns with rollresponse.issuccess = false
            
            user.Rolls--;


            List<Cat> cats = await GetCats();                           //gets catalogue of cats and draws a random one with rarity weights applied
            int total = 0;
            foreach (Cat c in cats) { total += c.Weight(); }

            int roll = Random.Shared.Next(total);
            Cat? rolled = null;
            foreach (Cat c in cats)
            {
                roll -= c.Weight();
                if (roll < 0) { rolled = c; break; }
            }
            if (rolled != null)                     //if rolled is null somethign is wrong but if not we add 1 of that type of cat to the user's collection(usercats)
            {
                int result = await AddUserCat(userId, rolled.Name);
                if (result == 0) return null;
            }
            else { return null; }
            CatResponse catResponse  = new CatResponse { Id = rolled.Id, Name = rolled.Name , Rarity = rolled.Rarity };
            UserResponse userResponse = new UserResponse { Id = user.Id, Name = user.Name , Rolls = user.Rolls, LastEntry = user.LastEntry };
            RollResponse rollResponse = new RollResponse { Cat = catResponse, User = userResponse, IsSuccess = true };
            return rollResponse;
        }  

        private async Task<int> AddUserCat(Guid user, string catName)           //Tries to add 1 to the count of a usercat and returns its total (0 if sumtinwong, 1 if just created)
        {
            if (string.IsNullOrEmpty(catName)) { return 0; }
            Cat? cat = await catRepo.GetCatByName(catName);
            if (cat == null) { lg.LogWarning("couldnt find the cat in the db or somethign went wrong"); return 0; }

            UserCat? userCat = await userCatRepo.GetUserCat(user, cat.Id);
            if(userCat != null) { userCat.Found++; await userCatRepo.Save(); return userCat.Found; }             //Add 1 to the duplicates

            userCat = new UserCat { Cat = cat, UserId = user, Found = 1 , Discovered = DateOnly.FromDateTime(DateTime.Now)};
            await userCatRepo.AddUserCat(userCat);
            return 1;

        }
    }
}
