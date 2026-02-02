using BookStore.Data;
using BookStore.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Services
{
    public class RecommendationService
    {
        private readonly AppDbContext _context;

        public RecommendationService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Book>> GetRecommendedBooksAsync(string userId, int count = 5)
        {
            // Get user's purchase history
            var userBooks = await _context.Orders
                .Where(o => o.UserId == userId)
                .SelectMany(o => o.OrderItems)
                .Select(oi => oi.Book)
                .ToListAsync();

            if (!userBooks.Any())
            {
                // New user - return popular books
                return await GetPopularBooksAsync(count);
            }

            // Get categories user has bought from
            var userCategories = userBooks.Select(b => b.CategoryId).Distinct().ToList();

            // Find books in same categories that user hasn't bought
            var recommendations = await _context.Books
                .Where(b => userCategories.Contains(b.CategoryId) && 
                           !userBooks.Select(ub => ub.Id).Contains(b.Id))
                .OrderByDescending(b => b.ViewCount)
                .Take(count)
                .Include(b => b.Category)
                .Include(b => b.Reviews)
                .ToListAsync();

            return recommendations;
        }

        public async Task<List<Book>> GetSimilarBooksAsync(int bookId, int count = 4)
        {
            var book = await _context.Books.FindAsync(bookId);
            if (book == null) return new List<Book>();

            return await _context.Books
                .Where(b => b.CategoryId == book.CategoryId && b.Id != bookId)
                .OrderByDescending(b => b.ViewCount)
                .Take(count)
                .Include(b => b.Category)
                .Include(b => b.Reviews)
                .ToListAsync();
        }

        public async Task<List<Book>> GetPopularBooksAsync(int count = 10)
        {
            return await _context.Books
                .OrderByDescending(b => b.ViewCount)
                .ThenByDescending(b => b.Reviews.Average(r => (double?)r.Rating) ?? 0)
                .Take(count)
                .Include(b => b.Category)
                .Include(b => b.Reviews)
                .ToListAsync();
        }

        public async Task<List<Book>> GetFeaturedBooksAsync(int count = 6)
        {
            return await _context.Books
                .Where(b => b.IsFeatured)
                .OrderByDescending(b => b.CreatedAt)
                .Take(count)
                .Include(b => b.Category)
                .Include(b => b.Reviews)
                .ToListAsync();
        }
    }
}