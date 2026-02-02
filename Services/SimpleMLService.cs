using BookStore.Data;
using BookStore.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Services
{
    public class SimpleMLService
    {
        private readonly AppDbContext _context;

        public SimpleMLService(AppDbContext context)
        {
            _context = context;
        }

        // Collaborative Filtering - "Users who bought this also bought"
        public async Task<List<Book>> GetCollaborativeRecommendationsAsync(string userId, int count = 5)
        {
            // Get books user has purchased
            var userBooks = await _context.Orders
                .Where(o => o.UserId == userId)
                .SelectMany(o => o.OrderItems)
                .Select(oi => oi.BookId)
                .ToListAsync();

            if (!userBooks.Any()) return new List<Book>();

            // Find users who bought similar books
            var similarUsers = await _context.Orders
                .Where(o => o.UserId != userId)
                .SelectMany(o => o.OrderItems)
                .Where(oi => userBooks.Contains(oi.BookId))
                .Select(oi => oi.Order.UserId)
                .Distinct()
                .ToListAsync();

            // Get books these similar users bought that current user hasn't
            var recommendations = await _context.Orders
                .Where(o => similarUsers.Contains(o.UserId))
                .SelectMany(o => o.OrderItems)
                .Where(oi => !userBooks.Contains(oi.BookId))
                .GroupBy(oi => oi.BookId)
                .OrderByDescending(g => g.Count()) // Most popular among similar users
                .Take(count)
                .Select(g => g.First().Book)
                .ToListAsync();

            return recommendations;
        }

        // Content-Based Filtering - Similar books based on features
        public async Task<List<Book>> GetContentBasedRecommendationsAsync(int bookId, int count = 5)
        {
            var targetBook = await _context.Books
                .Include(b => b.Category)
                .Include(b => b.Reviews)
                .FirstOrDefaultAsync(b => b.Id == bookId);

            if (targetBook == null) return new List<Book>();

            var allBooks = await _context.Books
                .Where(b => b.Id != bookId)
                .Include(b => b.Category)
                .Include(b => b.Reviews)
                .ToListAsync();

            // Calculate similarity scores
            var similarities = allBooks.Select(book => new
            {
                Book = book,
                Similarity = CalculateSimilarity(targetBook, book)
            })
            .OrderByDescending(x => x.Similarity)
            .Take(count)
            .Select(x => x.Book)
            .ToList();

            return similarities;
        }

        // K-Means Clustering for customer segmentation
        public async Task<string> GetCustomerSegmentAsync(string userId)
        {
            var userStats = await GetUserStatsAsync(userId);
            
            // Simple rule-based segmentation (in real ML, use K-means)
            if (userStats.TotalSpent > 500 && userStats.OrderCount > 10)
                return "Premium Customer";
            else if (userStats.TotalSpent > 100 && userStats.OrderCount > 3)
                return "Regular Customer";
            else if (userStats.OrderCount > 0)
                return "New Customer";
            else
                return "Browser";
        }

        // Demand forecasting using linear regression
        public async Task<int> PredictDemandAsync(int bookId, int daysAhead = 30)
        {
            // Get historical sales data
            var salesHistory = await _context.Orders
                .Where(o => o.OrderDate >= DateTime.Now.AddDays(-90))
                .SelectMany(o => o.OrderItems)
                .Where(oi => oi.BookId == bookId)
                .GroupBy(oi => oi.Order.OrderDate.Date)
                .Select(g => new { Date = g.Key, Quantity = g.Sum(x => x.Quantity) })
                .OrderBy(x => x.Date)
                .ToListAsync();

            if (salesHistory.Count < 7) return 0; // Need at least a week of data

            // Simple linear regression
            var avgDailySales = salesHistory.Average(x => x.Quantity);
            var trend = CalculateTrend(salesHistory.Select(x => (double)x.Quantity).ToList());
            
            return Math.Max(0, (int)(avgDailySales * daysAhead + trend * daysAhead));
        }

        // Price elasticity analysis
        public async Task<decimal> GetOptimalPriceAsync(int bookId)
        {
            var book = await _context.Books.FindAsync(bookId);
            if (book == null) return 0;

            // Analyze price vs demand relationship
            var competitor_avg = await _context.Books
                .Where(b => b.CategoryId == book.CategoryId && b.Id != bookId)
                .AverageAsync(b => b.Price);

            var demand_score = book.ViewCount / Math.Max(1, DateTime.Now.Subtract(book.CreatedAt).Days);
            var rating_multiplier = book.AverageRating / 5.0;

            // Simple pricing algorithm
            var optimal_price = competitor_avg * (decimal)rating_multiplier * (decimal)(1 + demand_score / 100);
            
            return Math.Round(optimal_price, 2);
        }

        private double CalculateSimilarity(Book book1, Book book2)
        {
            double similarity = 0;

            // Category similarity (40% weight)
            if (book1.CategoryId == book2.CategoryId)
                similarity += 0.4;

            // Author similarity (30% weight)
            if (book1.Author.Equals(book2.Author, StringComparison.OrdinalIgnoreCase))
                similarity += 0.3;

            // Rating similarity (20% weight)
            var ratingDiff = Math.Abs(book1.AverageRating - book2.AverageRating);
            similarity += 0.2 * (1 - ratingDiff / 5.0);

            // Price similarity (10% weight)
            var priceDiff = Math.Abs(book1.Price - book2.Price);
            var maxPrice = Math.Max(book1.Price, book2.Price);
            if (maxPrice > 0)
                similarity += 0.1 * (1 - (double)(priceDiff / maxPrice));

            return similarity;
        }

        private async Task<UserStats> GetUserStatsAsync(string userId)
        {
            var orders = await _context.Orders
                .Where(o => o.UserId == userId)
                .Include(o => o.OrderItems)
                .ToListAsync();

            return new UserStats
            {
                OrderCount = orders.Count,
                TotalSpent = orders.Sum(o => o.TotalAmount),
                AvgOrderValue = orders.Any() ? orders.Average(o => o.TotalAmount) : 0,
                DaysSinceLastOrder = orders.Any() ? 
                    (DateTime.Now - orders.Max(o => o.OrderDate)).Days : int.MaxValue
            };
        }

        private double CalculateTrend(List<double> values)
        {
            if (values.Count < 2) return 0;

            var n = values.Count;
            var sumX = n * (n - 1) / 2.0; // 0 + 1 + 2 + ... + (n-1)
            var sumY = values.Sum();
            var sumXY = values.Select((y, x) => x * y).Sum();
            var sumX2 = values.Select((_, x) => x * x).Sum();

            return (n * sumXY - sumX * sumY) / (n * sumX2 - sumX * sumX);
        }
    }

    public class UserStats
    {
        public int OrderCount { get; set; }
        public decimal TotalSpent { get; set; }
        public decimal AvgOrderValue { get; set; }
        public int DaysSinceLastOrder { get; set; }
    }
}