using BookStore.Data;
using BookStore.Models;
using BookStore.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SimpleMLService _simpleMLService;
        private readonly RecommendationService _recommendationService;

        public IndexModel(AppDbContext context, UserManager<ApplicationUser> userManager, 
            SimpleMLService simpleMLService, RecommendationService recommendationService)
        {
            _context = context;
            _userManager = userManager;
            _simpleMLService = simpleMLService;
            _recommendationService = recommendationService;
        }

        public List<Book> TopBooks { get; set; } = new();
        public List<Book> RecommendedBooks { get; set; } = new();
        public List<Book> RecentlyViewedBooks { get; set; } = new();
        public List<Book> PopularBooks { get; set; } = new();
        public string CustomerSegment { get; set; } = "";
        public bool HasPersonalizedContent { get; set; }

        public async Task OnGetAsync()
        {
            // Load featured books
            TopBooks = await _context.Books
                .Include(b => b.Category)
                .Include(b => b.Reviews)
                .Where(b => b.IsFeatured || !string.IsNullOrEmpty(b.CoverImage))
                .OrderByDescending(b => b.IsFeatured)
                .ThenByDescending(b => b.ViewCount)
                .Take(5)
                .ToListAsync();

            var userId = _userManager.GetUserId(User);
            if (userId != null)
            {
                await LoadPersonalizedContentAsync(userId);
            }
            else
            {
                await LoadGeneralContentAsync();
            }
        }

        private async Task LoadPersonalizedContentAsync(string userId)
        {
            HasPersonalizedContent = true;
            
            // Get customer segment
            CustomerSegment = await _simpleMLService.GetCustomerSegmentAsync(userId);
            
            // Get AI-powered recommendations
            RecommendedBooks = await _simpleMLService.GetCollaborativeRecommendationsAsync(userId, 6);
            
            // If no collaborative recommendations, use regular recommendations
            if (!RecommendedBooks.Any())
            {
                RecommendedBooks = await _recommendationService.GetRecommendedBooksAsync(userId, 6);
            }
            
            // Get recently viewed books
            RecentlyViewedBooks = await _context.RecentlyViewed
                .Where(rv => rv.UserId == userId)
                .Include(rv => rv.Book!)
                .ThenInclude(b => b.Category)
                .Include(rv => rv.Book!)
                .ThenInclude(b => b.Reviews)
                .OrderByDescending(rv => rv.ViewedAt)
                .Take(6)
                .Select(rv => rv.Book!)
                .ToListAsync();
        }

        private async Task LoadGeneralContentAsync()
        {
            HasPersonalizedContent = false;
            
            // Show popular books for non-logged-in users
            PopularBooks = await _context.Books
                .Include(b => b.Category)
                .Include(b => b.Reviews)
                .OrderByDescending(b => b.ViewCount)
                .ThenByDescending(b => b.Reviews.Count)
                .Take(6)
                .ToListAsync();
        }
    }
}
