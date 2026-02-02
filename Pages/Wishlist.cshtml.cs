using BookStore.Data;
using BookStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Pages
{
    [Authorize]
    public class WishlistModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public WishlistModel(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public List<Wishlist> WishlistItems { get; set; } = new();

        public async Task OnGetAsync()
        {
            var userId = _userManager.GetUserId(User)!;
            WishlistItems = await _context.Wishlists
                .Where(w => w.UserId == userId)
                .Include(w => w.Book)
                .ThenInclude(b => b!.Category)
                .Include(w => w.Book)
                .ThenInclude(b => b!.Reviews)
                .OrderByDescending(w => w.CreatedAt)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostRemoveFromWishlistAsync(int wishlistId)
        {
            var userId = _userManager.GetUserId(User)!;
            var wishlistItem = await _context.Wishlists
                .FirstOrDefaultAsync(w => w.Id == wishlistId && w.UserId == userId);

            if (wishlistItem != null)
            {
                _context.Wishlists.Remove(wishlistItem);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Book removed from wishlist!";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostMoveToCartAsync(int wishlistId)
        {
            var userId = _userManager.GetUserId(User)!;
            var wishlistItem = await _context.Wishlists
                .Include(w => w.Book)
                .FirstOrDefaultAsync(w => w.Id == wishlistId && w.UserId == userId);

            if (wishlistItem?.Book == null)
            {
                TempData["ErrorMessage"] = "Book not found!";
                return RedirectToPage();
            }

            if (wishlistItem.Book.Stock <= 0)
            {
                TempData["ErrorMessage"] = "Book is out of stock!";
                return RedirectToPage();
            }

            var existingCartItem = await _context.CartItems
                .FirstOrDefaultAsync(c => c.UserId == userId && c.BookId == wishlistItem.BookId);

            if (existingCartItem != null)
            {
                existingCartItem.Quantity++;
            }
            else
            {
                _context.CartItems.Add(new CartItem
                {
                    UserId = userId,
                    BookId = wishlistItem.BookId,
                    Quantity = 1
                });
            }

            _context.Wishlists.Remove(wishlistItem);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Book moved to cart!";
            return RedirectToPage();
        }
    }
}