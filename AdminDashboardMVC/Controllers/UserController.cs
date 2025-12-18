using AdminDashboardMVC.Models;
using E_Commerce.Core.Entities.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdminDashboardMVC.Controllers
{
   // [Authorize(Roles = "Admin")]
    //[Authorize]

    public class UserController : Controller
    {
        private readonly UserManager<UserApp> userManager;
        private readonly RoleManager<IdentityRole> roleManager;

        public UserController(UserManager<UserApp> userManager,RoleManager<IdentityRole> roleManager)
        {
            this.userManager = userManager;
            this.roleManager = roleManager;
        }
        public async Task<IActionResult> Index(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                var users = await userManager.Users.Select(u => new UserViewModel()
                {
                    Id = u.Id,
                    DisplayName = u.DisplayName,
                    Email = u.Email,
                    PhoneNumber = u.PhoneNumber,
                    Gender = u.Gender,
                    UserName = u.UserName,
                    Roles = userManager.GetRolesAsync(u).Result,

                }).ToListAsync();
                return View(users);

            }
            else
            {
                var user = await userManager.FindByEmailAsync(email);

                if (user is not null)
                {
                    var maping = new UserViewModel()
                    {
                        Id = user.Id,
                        DisplayName = user.DisplayName,
                        Email = user.Email,
                        PhoneNumber = user.PhoneNumber,
                        Gender = user.Gender,
                        UserName = user.UserName,
                        Roles = userManager.GetRolesAsync(user).Result,
                    };
                    return View(new List<UserViewModel>() { maping });
                }
                else
                {
                    return View(new List<UserViewModel>());
                }
            }
           
        }

        public async Task<IActionResult> Edit(string id)
        {
            var user = await userManager.FindByIdAsync(id);
            var allRoles = await roleManager.Roles.ToListAsync();
            var UserView = new UserRoleViewModel()
            {
                UserId = user.Id,
                UserName = user.UserName,
                Roles = allRoles.Select(r => new RoleViewModel()
                {
                    Id = r.Id,
                    Name = r.Name,
                    IsSelected = userManager.IsInRoleAsync(user, r.Name).Result
                }).ToList()
            };
            return View(UserView);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(string id ,UserRoleViewModel model)
        {
            var user = await userManager.FindByIdAsync(model.UserId);
            var allRoles = await userManager.GetRolesAsync(user);
            foreach(var role in model.Roles)
            {
                if(allRoles.Any(r=>r==role.Name) && !role.IsSelected)
                {
                   await userManager.RemoveFromRoleAsync(user, role.Name);
                }
                if(!allRoles.Any(r => r == role.Name) && role.IsSelected)
                {
                    await userManager.AddToRoleAsync(user, role.Name);
                }
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
