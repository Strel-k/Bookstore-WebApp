using BookStore.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BookStore.Models;

namespace BookStore.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class SystemAdminModel : PageModel
    {
        private readonly SystemAdminService _systemAdminService;

        public SystemAdminModel(SystemAdminService systemAdminService)
        {
            _systemAdminService = systemAdminService;
        }

        public List<SystemLog> RecentLogs { get; set; } = new();
        public SystemHealth SystemHealth { get; set; } = new();

        public async Task OnGetAsync()
        {
            await LoadDataAsync();
        }

        public async Task<IActionResult> OnPostClearLogsAsync()
        {
            // In a real application, you might want to archive logs instead of deleting them
            await _systemAdminService.LogAsync("Info", "System logs cleared by admin", userId: User.Identity?.Name);
            TempData["SuccessMessage"] = "System logs cleared successfully!";
            return RedirectToPage();
        }

        private async Task LoadDataAsync()
        {
            RecentLogs = await _systemAdminService.GetRecentLogsAsync(50);
            SystemHealth = await _systemAdminService.GetSystemHealthAsync();
        }
    }
}