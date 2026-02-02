using BookStore.Data;
using BookStore.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Pages.Books
{
    public class DetailsModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DetailsModel(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public Book Book { get; set; } = new();
        public List<Review> Reviews { get; set; } = new();
        public double AverageRating { get; set; }

        [BindProperty]
        public int Rating { get; set; }
        [BindProperty]
        public string Comment { get; set; } = "";

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var book = await _context.Books
                .Include(b => b.Category)
                .Include(b => b.Reviews)
                    .ThenInclude(r => r.User)
                .FirstOrDefaultAsync(b => b.Id == id);
            
            if (book == null)
                return NotFound();

            Book = book;
            Reviews = book.Reviews.OrderByDescending(r => r.CreatedAt).ToList();
            AverageRating = Reviews.Any() ? Reviews.Average(r => r.Rating) : 0;
            return Page();
        }

        public async Task<IActionResult> OnPostAddReviewAsync(int id)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null)
                return RedirectToPage("/Account/Login");

            var review = new Review
            {
                BookId = id,
                UserId = userId,
                Rating = Rating,
                Comment = Comment
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Review added successfully!";
            return RedirectToPage(new { id });
        }
    }
}
