using BookStore.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BookStore.ViewComponents
{
    public class CurrentUserViewComponent : ViewComponent
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public CurrentUserViewComponent(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync((ClaimsPrincipal)User);
                var displayName = user?.FullName ?? User.Identity.Name ?? "";
                return Content(displayName);
            }
            return Content("");
        }
    }
}