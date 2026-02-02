using BookStore.Data;
using BookStore.Models;
using BookStore.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Pages
{
    public class BooksModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly OpenLibraryService _openLibraryService;
        private readonly RecommendationService _recommendationService;
        private readonly SimpleMLService _simpleMLService;

        public BooksModel(AppDbContext context, UserManager<ApplicationUser> userManager, 
            OpenLibraryService openLibraryService, RecommendationService recommendationService,
            SimpleMLService simpleMLService)
        {
            _context = context;
            _userManager = userManager;
            _openLibraryService = openLibraryService;
            _recommendationService = recommendationService;
            _simpleMLService = simpleMLService;
        }

        public List<Book> Books { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public List<Book> RecommendedBooks { get; set; } = new();
        public List<Book> RecentlyViewedBooks { get; set; } = new();
        
        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }
        
        [BindProperty(SupportsGet = true)]
        public int? CategoryFilter { get; set; }
        
        [BindProperty(SupportsGet = true)]
        public string? SortBy { get; set; }
        
        [BindProperty(SupportsGet = true)]
        public decimal? MinPrice { get; set; }
        
        [BindProperty(SupportsGet = true)]
        public decimal? MaxPrice { get; set; }
        
        [BindProperty(SupportsGet = true)]
        public int? MinRating { get; set; }
        
        [BindProperty(SupportsGet = true)]
        public int PageNumber { get; set; } = 1;
        
        public int PageSize { get; set; } = 12;
        public int TotalPages { get; set; }
        public int TotalBooks { get; set; }

        public async Task OnGetAsync()
        {
            Categories = await _context.Categories.ToListAsync();
            await LoadBooksWithPaginationAsync();
            await LoadUserSpecificDataAsync();
        }

        public async Task<IActionResult> OnGetSearchAsync()
        {
            await LoadBooksWithPaginationAsync();
            return Partial("_BooksList", this);
        }

        public async Task<IActionResult> OnPostLoadApiBooks(int? categoryId = null)
        {
            var category = categoryId.HasValue ? await _context.Categories.FindAsync(categoryId) : null;
            var query = category?.Name.ToLower() ?? "bestseller";
            
            var apiBooks = await _openLibraryService.GetBooksAsync(query, 10);
            
            foreach (var book in apiBooks)
            {
                var existingBook = await _context.Books.FirstOrDefaultAsync(b => b.ISBN == book.ISBN);
                if (existingBook == null)
                {
                    book.CategoryId = categoryId;
                    _context.Books.Add(book);
                    await _context.SaveChangesAsync();
                    
                    // Auto-load reviews for new books
                    var adminUser = await _userManager.FindByEmailAsync("admin@bookstore.com");
                    if (adminUser != null)
                    {
                        var reviews = await _openLibraryService.GetBookReviewsAsync(book.Title, book.Author, adminUser.Id);
                        if (reviews.Any())
                        {
                            foreach (var review in reviews)
                            {
                                review.BookId = book.Id;
                                _context.Reviews.Add(review);
                            }
                            await _context.SaveChangesAsync();
                        }
                    }
                }
            }
            
            await _context.SaveChangesAsync();
            var categoryName = category?.Name ?? "General";
            TempData["SuccessMessage"] = $"Added {apiBooks.Count} {categoryName} books with reviews from Google Books API!";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostLoadReviewsAsync(int bookId)
        {
            var book = await _context.Books.FindAsync(bookId);
            if (book == null) return NotFound();

            var existingReviews = await _context.Reviews.Where(r => r.BookId == bookId).CountAsync();
            if (existingReviews > 0)
            {
                TempData["InfoMessage"] = "Reviews already loaded for this book.";
                return RedirectToPage();
            }

            var adminUser = await _userManager.FindByEmailAsync("admin@bookstore.com");
            if (adminUser == null) return BadRequest("Admin user not found");

            var reviews = await _openLibraryService.GetBookReviewsAsync(book.Title, book.Author, adminUser.Id);
            foreach (var review in reviews)
            {
                review.BookId = bookId;
                _context.Reviews.Add(review);
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Loaded {reviews.Count} reviews for {book.Title}!";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostAddToCartAsync(int bookId)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null)
                return RedirectToPage("/Account/Login");

            var book = await _context.Books.FindAsync(bookId);
            if (book == null || book.Stock <= 0)
            {
                TempData["ErrorMessage"] = "Book is out of stock!";
                return RedirectToPage();
            }

            var existingItem = await _context.CartItems
                .FirstOrDefaultAsync(c => c.UserId == userId && c.BookId == bookId);

            if (existingItem != null)
            {
                if (existingItem.Quantity >= book.Stock)
                {
                    TempData["ErrorMessage"] = "Cannot add more items than available stock!";
                    return RedirectToPage();
                }
                existingItem.Quantity++;
            }
            else
            {
                _context.CartItems.Add(new CartItem
                {
                    UserId = userId,
                    BookId = bookId,
                    Quantity = 1
                });
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Book added to cart!";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostAddToWishlistAsync(int bookId)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null)
                return RedirectToPage("/Account/Login");

            var existingWishlist = await _context.Wishlists
                .FirstOrDefaultAsync(w => w.UserId == userId && w.BookId == bookId);

            if (existingWishlist == null)
            {
                _context.Wishlists.Add(new Wishlist
                {
                    UserId = userId,
                    BookId = bookId
                });
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Book added to wishlist!";
            }
            else
            {
                TempData["InfoMessage"] = "Book is already in your wishlist!";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnGetViewBookAsync(int bookId)
        {
            var userId = _userManager.GetUserId(User);
            if (userId != null)
            {
                await TrackBookViewAsync(userId, bookId);
            }

            // Increment view count
            var book = await _context.Books.FindAsync(bookId);
            if (book != null)
            {
                book.ViewCount++;
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("/Books/Details", new { id = bookId });
        }

        public async Task<IActionResult> OnGetMLRecommendationsAsync(int bookId)
        {
            var similarBooks = await _simpleMLService.GetContentBasedRecommendationsAsync(bookId, 6);
            return Partial("_SimilarBooks", similarBooks);
        }

        public async Task<IActionResult> OnGetCustomerSegmentAsync()
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return BadRequest("User not found");

            var segment = await _simpleMLService.GetCustomerSegmentAsync(userId);
            return new JsonResult(new { segment });
        }

        private async Task LoadBooksWithPaginationAsync()
        {
            var query = _context.Books.Include(b => b.Category).Include(b => b.Reviews).AsQueryable();
            
            // Apply filters
            if (!string.IsNullOrEmpty(SearchTerm))
            {
                query = query.Where(b => b.Title.Contains(SearchTerm) || b.Author.Contains(SearchTerm));
            }
            
            if (CategoryFilter.HasValue)
            {
                query = query.Where(b => b.CategoryId == CategoryFilter);
            }
            
            if (MinPrice.HasValue)
            {
                query = query.Where(b => b.Price >= MinPrice);
            }
            
            if (MaxPrice.HasValue)
            {
                query = query.Where(b => b.Price <= MaxPrice);
            }
            
            if (MinRating.HasValue)
            {
                query = query.Where(b => b.Reviews.Any() && b.Reviews.Average(r => r.Rating) >= MinRating);
            }
            
            // Apply sorting
            query = SortBy switch
            {
                "price_asc" => query.OrderBy(b => b.Price),
                "price_desc" => query.OrderByDescending(b => b.Price),
                "title" => query.OrderBy(b => b.Title),
                "author" => query.OrderBy(b => b.Author),
                "rating" => query.OrderByDescending(b => b.Reviews.Any() ? b.Reviews.Average(r => (double)r.Rating) : 0),
                "newest" => query.OrderByDescending(b => b.CreatedAt),
                "popular" => query.OrderByDescending(b => b.ViewCount),
                _ => query.OrderBy(b => b.Id)
            };
            
            // Get total count for pagination
            TotalBooks = await query.CountAsync();
            TotalPages = (int)Math.Ceiling((double)TotalBooks / PageSize);
            
            // Apply pagination
            Books = await query
                .Skip((PageNumber - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
        }

        private async Task LoadUserSpecificDataAsync()
        {
            var userId = _userManager.GetUserId(User);
            if (userId != null)
            {
                // Load ML-powered recommendations
                RecommendedBooks = await _simpleMLService.GetCollaborativeRecommendationsAsync(userId, 4);
                
                // If no collaborative recommendations, fall back to regular recommendations
                if (!RecommendedBooks.Any())
                {
                    RecommendedBooks = await _recommendationService.GetRecommendedBooksAsync(userId, 4);
                }
                
                // Load recently viewed books
                RecentlyViewedBooks = await _context.RecentlyViewed
                    .Where(rv => rv.UserId == userId)
                    .Include(rv => rv.Book!)
                    .ThenInclude(b => b.Category)
                    .Include(rv => rv.Book!)
                    .ThenInclude(b => b.Reviews)
                    .OrderByDescending(rv => rv.ViewedAt)
                    .Take(4)
                    .Select(rv => rv.Book!)
                    .ToListAsync();
            }
        }

        private async Task TrackBookViewAsync(string userId, int bookId)
        {
            var existingView = await _context.RecentlyViewed
                .FirstOrDefaultAsync(rv => rv.UserId == userId && rv.BookId == bookId);

            if (existingView != null)
            {
                existingView.ViewedAt = DateTime.Now;
            }
            else
            {
                _context.RecentlyViewed.Add(new RecentlyViewed
                {
                    UserId = userId,
                    BookId = bookId
                });
            }

            await _context.SaveChangesAsync();
        }
    }
}

