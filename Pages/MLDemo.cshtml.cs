using BookStore.Data;
using BookStore.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BookStore.Models;

namespace BookStore.Pages
{
    [Authorize]
    public class MLDemoModel : PageModel
    {
        private readonly SimpleMLService _mlService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppDbContext _context;

        public MLDemoModel(SimpleMLService mlService, UserManager<ApplicationUser> userManager, AppDbContext context)
        {
            _mlService = mlService;
            _userManager = userManager;
            _context = context;
        }

        public List<Book> CollaborativeRecommendations { get; set; } = new();
        public List<Book> ContentBasedRecommendations { get; set; } = new();
        public string CustomerSegment { get; set; } = "";
        public int DemandForecast { get; set; }
        public decimal OptimalPrice { get; set; }

        [BindProperty]
        public int SelectedBookId { get; set; }

        public async Task OnGetAsync()
        {
            var userId = _userManager.GetUserId(User)!;
            
            // Get ML recommendations
            CollaborativeRecommendations = await _mlService.GetCollaborativeRecommendationsAsync(userId, 5);
            CustomerSegment = await _mlService.GetCustomerSegmentAsync(userId);

            // Get first book for content-based demo
            var firstBook = _context.Books.FirstOrDefault();
            if (firstBook != null)
            {
                SelectedBookId = firstBook.Id;
                ContentBasedRecommendations = await _mlService.GetContentBasedRecommendationsAsync(firstBook.Id, 5);
                DemandForecast = await _mlService.PredictDemandAsync(firstBook.Id, 30);
                OptimalPrice = await _mlService.GetOptimalPriceAsync(firstBook.Id);
            }
        }

        public async Task<IActionResult> OnPostAnalyzeBookAsync()
        {
            if (SelectedBookId > 0)
            {
                ContentBasedRecommendations = await _mlService.GetContentBasedRecommendationsAsync(SelectedBookId, 5);
                DemandForecast = await _mlService.PredictDemandAsync(SelectedBookId, 30);
                OptimalPrice = await _mlService.GetOptimalPriceAsync(SelectedBookId);
            }

            var userId = _userManager.GetUserId(User)!;
            CollaborativeRecommendations = await _mlService.GetCollaborativeRecommendationsAsync(userId, 5);
            CustomerSegment = await _mlService.GetCustomerSegmentAsync(userId);

            TempData["SuccessMessage"] = "ML Analysis completed!";
            return Page();
        }
    }
}