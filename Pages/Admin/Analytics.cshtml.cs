using BookStore.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BookStore.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class AnalyticsModel : PageModel
    {
        private readonly AdminAnalyticsService _analyticsService;

        public AnalyticsModel(AdminAnalyticsService analyticsService)
        {
            _analyticsService = analyticsService;
        }

        public SalesReport SalesReport { get; set; } = new();
        public CustomerAnalytics CustomerAnalytics { get; set; } = new();

        [BindProperty]
        public DateTime StartDate { get; set; } = DateTime.Now.AddDays(-30);

        [BindProperty]
        public DateTime EndDate { get; set; } = DateTime.Now;

        public async Task OnGetAsync()
        {
            await LoadAnalyticsAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await LoadAnalyticsAsync();
            return Page();
        }

        public async Task<IActionResult> OnGetExportCsvAsync(DateTime startDate, DateTime endDate)
        {
            var csv = await _analyticsService.ExportSalesReportToCsvAsync(startDate, endDate);
            var bytes = System.Text.Encoding.UTF8.GetBytes(csv);
            return File(bytes, "text/csv", $"sales-report-{startDate:yyyy-MM-dd}-to-{endDate:yyyy-MM-dd}.csv");
        }

        private async Task LoadAnalyticsAsync()
        {
            SalesReport = await _analyticsService.GetSalesReportAsync(StartDate, EndDate);
            CustomerAnalytics = await _analyticsService.GetCustomerAnalyticsAsync();
        }
    }
}