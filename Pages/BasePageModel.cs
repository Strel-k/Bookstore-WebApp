using BookStore.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BookStore.Pages
{
    public class BasePageModel : PageModel
    {
        protected readonly UserManager<ApplicationUser> UserManager;

        public BasePageModel(UserManager<ApplicationUser> userManager)
        {
            UserManager = userManager;
        }

        public string CurrentUserFullName
        {
            get
            {
                if (User.Identity?.IsAuthenticated == true)
                {
                    var user = UserManager.GetUserAsync(User).Result;
                    return user?.FullName ?? User.Identity.Name ?? "";
                }
                return "";
            }
        }
    }
}