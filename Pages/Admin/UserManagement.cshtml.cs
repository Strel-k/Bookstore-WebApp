using BookStore.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BookStore.Models;

namespace BookStore.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class UserManagementModel : PageModel
    {
        private readonly UserManagementService _userManagementService;
        private readonly UserManager<ApplicationUser> _userManager;

        public UserManagementModel(UserManagementService userManagementService, UserManager<ApplicationUser> userManager)
        {
            _userManagementService = userManagementService;
            _userManager = userManager;
        }

        public List<UserInfo> Users { get; set; } = new();

        [BindProperty]
        public string SuspensionReason { get; set; } = "";

        public async Task OnGetAsync()
        {
            Users = await _userManagementService.GetAllUsersAsync();
        }

        public async Task<IActionResult> OnPostSuspendUserAsync(string userId)
        {
            if (string.IsNullOrEmpty(SuspensionReason))
            {
                TempData["ErrorMessage"] = "Suspension reason is required!";
                return RedirectToPage();
            }

            var success = await _userManagementService.SuspendUserAsync(userId, SuspensionReason);
            if (success)
            {
                TempData["SuccessMessage"] = "User suspended successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to suspend user!";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostUnsuspendUserAsync(string userId)
        {
            var success = await _userManagementService.UnsuspendUserAsync(userId);
            if (success)
            {
                TempData["SuccessMessage"] = "User unsuspended successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to unsuspend user!";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostPromoteToManagerAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                TempData["ErrorMessage"] = "User not found!";
                return RedirectToPage();
            }

            var result = await _userManager.AddToRoleAsync(user, "Manager");
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = $"User {user.UserName} promoted to Manager!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to promote user!";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostResetPasswordAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                TempData["ErrorMessage"] = "User not found!";
                return RedirectToPage();
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var newPassword = "TempPassword123!";
            var result = await _userManager.ResetPasswordAsync(user, token, newPassword);

            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = $"Password reset for {user.UserName}. New password: {newPassword}";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to reset password!";
            }

            return RedirectToPage();
        }
    }
}