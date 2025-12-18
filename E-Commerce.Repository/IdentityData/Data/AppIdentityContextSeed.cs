using E_Commerce.Core.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace E_Commerce.Repository.IdentityData.Data
{
    public static class AppIdentityContextSeed
    {
        public static async Task SeedUserAsync(UserManager<UserApp> userManager)
        {
            if (userManager.Users.Count() == 0)
            {

                var user = new UserApp()
                {
                    DisplayName = "Mohamed Bedir",
                    Email = "Ozombedir@gmail.com",
                    Gender="Male",
                    UserName = "Ozom Bedir",
                    PhoneNumber = "01002546748"
                };

                await userManager.CreateAsync(user, "13579bdir");

            }


        }
    }
}
