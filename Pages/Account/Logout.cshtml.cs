using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using AmandaNoty.Models;
using Microsoft.AspNetCore.Mvc;

namespace AmandaNoty.Pages.Account
{
    public class LogoutModel : PageModel
    {
        private readonly SignInManager<Officer> _signInManager;

        public LogoutModel(SignInManager<Officer> signInManager)
        {
            _signInManager = signInManager;
        }

        public async Task<IActionResult> OnPost()
        {
            await _signInManager.SignOutAsync();
            return RedirectToPage("/Index");
        }
    }
}
