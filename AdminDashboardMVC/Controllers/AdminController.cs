using AdminDashboardMVC.Models;
using E_Commerce.Core.Entities.Identity;
using E_Commerce.Core.Service.Contracts;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AdminDashboardMVC.Controllers
{
    public class AdminController : Controller
    {
        private readonly SignInManager<UserApp> signInManager;
        private readonly IAuthService authService;

        public AdminController(UserManager<UserApp> userManager,SignInManager<UserApp> signInManager,
            IAuthService authService)
        {
            UserManager = userManager;
            this.signInManager = signInManager;
            this.authService = authService;
        }

        public UserManager<UserApp> UserManager { get; }

        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginDto login)
        {
            
            var user=await UserManager.FindByEmailAsync(login.Email);
            if (user == null)
            {
                ModelState.AddModelError("Email", "InValid Email");
                return RedirectToAction(nameof(login));
            }
            var res=await signInManager.CheckPasswordSignInAsync(user, login.Password,false);
            if (!res.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "You are not Authorithezed");
                return RedirectToAction(nameof(login));
            }

            var Roles = await UserManager.GetRolesAsync(user);
            if(!Roles.Contains("admin"))
            {

                ModelState.AddModelError(string.Empty, "You are not Authorithezed");
                return RedirectToAction(nameof(login));
            }

          
             var token = authService.CreateTokenAsync(user, UserManager);
             return Ok(new {Token=token});
               // return RedirectToAction("Index", "Home");
           
                

        }
        public async Task<IActionResult> LogOut()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }

        public IActionResult GoogleLogin()
        {
            var prop = new AuthenticationProperties { RedirectUri = Url.Action("googleResponse") };
            return Challenge(prop,GoogleDefaults.AuthenticationScheme);
        }

        public async Task<IActionResult> GoogleResponse()
        {
            var res = await HttpContext.AuthenticateAsync(GoogleDefaults.AuthenticationScheme);
            var claims = res.Principal.Identities.FirstOrDefault().Claims.Select(claim => new
            {
                claim.Issuer,
                claim.OriginalIssuer,
                claim.Value,
                claim.Type
            });
            return RedirectToAction("Index", "Home");
        }


    }
}
