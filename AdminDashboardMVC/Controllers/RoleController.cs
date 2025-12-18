using AdminDashboardMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdminDashboardMVC.Controllers
{
   // [Authorize(Roles ="Admin")]
    //[Authorize]
    public class RoleController : Controller
    {
        private readonly RoleManager<IdentityRole> roleManager;

        public RoleController(RoleManager<IdentityRole> roleManager)
        {
            this.roleManager = roleManager;
        }
        public async Task<IActionResult> Index()
        {
            var roles = await roleManager.Roles.ToListAsync();
            return View(roles);
        }

        [HttpPost]
        public async Task<IActionResult> Create(RoleFormViewModel model)
        {
            
            if (ModelState.IsValid)
            {
                var RoleExist = await roleManager.RoleExistsAsync(model.Name);
                if (!RoleExist)
                {
                    await roleManager.CreateAsync(new IdentityRole(model.Name.Trim()));
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    ModelState.AddModelError("Name", "Role Is Exist");
                    return View("Index",await roleManager.Roles.ToListAsync());
                }

            }
            return RedirectToAction(nameof(Index));


        }
        //[HttpDelete]
        public async Task<IActionResult> Delete(string id)
        {
            var role=await roleManager.FindByIdAsync(id);
            await roleManager.DeleteAsync(role);
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var role = await roleManager.FindByIdAsync(id);
            var mapedrole = new RoleViewModel()
            {
                Name = role.Name,
            };
            return View(mapedrole);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(string id,RoleViewModel model)
        {
            if (ModelState.IsValid)
            {
                var roleExist = await roleManager.RoleExistsAsync(model.Name);
                if (!roleExist)
                {
                    var role = await roleManager.FindByIdAsync(id);
                    role.Name=model.Name;
                    await roleManager.UpdateAsync(role);
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    ModelState.AddModelError("Name", "Role Is Exist");
                    return View("Index",await roleManager.Roles.ToListAsync());
                }
            }          
            return RedirectToAction(nameof(Index));
        }
    }
}
