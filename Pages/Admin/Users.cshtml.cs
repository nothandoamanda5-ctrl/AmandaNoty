using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AmandaNoty.Models;
using Microsoft.EntityFrameworkCore;

namespace AmandaNoty.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class UsersModel : PageModel
    {
        private readonly UserManager<Officer> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UsersModel(UserManager<Officer> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public List<Officer> Users { get; set; } = new List<Officer>();
        public List<IdentityRole> Roles { get; set; } = new List<IdentityRole>();
        public Dictionary<string, List<string>> UserRolesDict { get; set; } = new Dictionary<string, List<string>>();

        public async Task OnGet()
        {
            Users = await _userManager.Users.ToListAsync();
            Roles = await _roleManager.Roles.ToListAsync();

            foreach (var u in Users)
            {
                var roles = await _userManager.GetRolesAsync(u);
                UserRolesDict[u.Id] = roles.ToList();
            }
        }

        public async Task<IActionResult> OnPostAsync(string userId, string role, string action)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            if (action == "add")
            {
                if (!await _roleManager.RoleExistsAsync(role))
                {
                    await _roleManager.CreateAsync(new IdentityRole(role));
                }
                await _userManager.AddToRoleAsync(user, role);
            }
            else if (action == "remove")
            {
                if (await _userManager.IsInRoleAsync(user, role))
                {
                    await _userManager.RemoveFromRoleAsync(user, role);
                }
            }

            return RedirectToPage();
        }
    }
}
