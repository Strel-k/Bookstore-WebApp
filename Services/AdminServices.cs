using BookStore.Data;
using BookStore.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace BookStore.Services
{
    public class AdminAnalyticsService
    {
        private readonly AppDbContext _context;

        public AdminAnalyticsService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<SalesReport> GetSalesReportAsync(DateTime startDate, DateTime endDate)
        {
            var orders = await _context.Orders
                .Where(o => o.OrderDate >= startDate && o.OrderDate <= endDate && o.Status != "Cancelled")
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Book)
                .ThenInclude(b => b.Category)
                .ToListAsync();

            return new SalesReport
            {
                StartDate = startDate,
                EndDate = endDate,
                TotalRevenue = orders.Sum(o => o.TotalAmount),
                TotalOrders = orders.Count,
                AverageOrderValue = orders.Any() ? orders.Average(o => o.TotalAmount) : 0,
                TopCategories = orders.SelectMany(o => o.OrderItems)
                    .GroupBy(oi => oi.Book.Category?.Name ?? "Unknown")
                    .Select(g => new CategorySales { Category = g.Key, Revenue = g.Sum(oi => oi.Price * oi.Quantity) })
                    .OrderByDescending(cs => cs.Revenue)
                    .Take(10)
                    .ToList(),
                TopBooks = orders.SelectMany(o => o.OrderItems)
                    .GroupBy(oi => oi.Book)
                    .Select(g => new BookSales { Book = g.Key, Quantity = g.Sum(oi => oi.Quantity), Revenue = g.Sum(oi => oi.Price * oi.Quantity) })
                    .OrderByDescending(bs => bs.Revenue)
                    .Take(10)
                    .ToList()
            };
        }

        public async Task<CustomerAnalytics> GetCustomerAnalyticsAsync()
        {
            var totalCustomers = await _context.Users.CountAsync();
            var activeCustomers = await _context.Orders
                .Where(o => o.OrderDate >= DateTime.Now.AddDays(-30))
                .Select(o => o.UserId)
                .Distinct()
                .CountAsync();

            var customerLifetimeValues = await _context.Orders
                .Where(o => o.Status != "Cancelled")
                .GroupBy(o => o.UserId)
                .Select(g => new { UserId = g.Key, TotalSpent = g.Sum(o => o.TotalAmount) })
                .ToListAsync();

            return new CustomerAnalytics
            {
                TotalCustomers = totalCustomers,
                ActiveCustomers = activeCustomers,
                AverageLifetimeValue = customerLifetimeValues.Any() ? customerLifetimeValues.Average(clv => clv.TotalSpent) : 0,
                TopCustomers = customerLifetimeValues
                    .OrderByDescending(clv => clv.TotalSpent)
                    .Take(10)
                    .Select(clv => new CustomerValue { UserId = clv.UserId, TotalSpent = clv.TotalSpent })
                    .ToList()
            };
        }

        public async Task<string> ExportSalesReportToCsvAsync(DateTime startDate, DateTime endDate)
        {
            var report = await GetSalesReportAsync(startDate, endDate);
            var csv = new StringBuilder();
            
            csv.AppendLine("Sales Report");
            csv.AppendLine($"Period: {startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}");
            csv.AppendLine($"Total Revenue: ${report.TotalRevenue:F2}");
            csv.AppendLine($"Total Orders: {report.TotalOrders}");
            csv.AppendLine($"Average Order Value: ${report.AverageOrderValue:F2}");
            csv.AppendLine();
            
            csv.AppendLine("Top Categories");
            csv.AppendLine("Category,Revenue");
            foreach (var category in report.TopCategories)
            {
                csv.AppendLine($"{category.Category},${category.Revenue:F2}");
            }
            
            return csv.ToString();
        }
    }

    public class UserManagementService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppDbContext _context;

        public UserManagementService(UserManager<ApplicationUser> userManager, AppDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<List<UserInfo>> GetAllUsersAsync()
        {
            var users = await _userManager.Users.ToListAsync();
            var userInfos = new List<UserInfo>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                var orderCount = await _context.Orders.CountAsync(o => o.UserId == user.Id);
                var totalSpent = await _context.Orders
                    .Where(o => o.UserId == user.Id && o.Status != "Cancelled")
                    .SumAsync(o => o.TotalAmount);

                userInfos.Add(new UserInfo
                {
                    User = user,
                    Roles = roles.ToList(),
                    OrderCount = orderCount,
                    TotalSpent = totalSpent,
                    LastLoginDate = user.LastLoginDate
                });
            }

            return userInfos.OrderByDescending(ui => ui.User.CreatedAt).ToList();
        }

        public async Task<bool> SuspendUserAsync(string userId, string reason)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;

            user.IsSuspended = true;
            user.SuspensionReason = reason;
            user.SuspendedAt = DateTime.Now;

            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded;
        }

        public async Task<bool> UnsuspendUserAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;

            user.IsSuspended = false;
            user.SuspensionReason = null;
            user.SuspendedAt = null;

            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded;
        }
    }

    public class ContentManagementService
    {
        private readonly AppDbContext _context;

        public ContentManagementService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Review>> GetPendingReviewsAsync()
        {
            return await _context.Reviews
                .Where(r => r.IsApproved == false)
                .Include(r => r.User)
                .Include(r => r.Book)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> ApproveReviewAsync(int reviewId)
        {
            var review = await _context.Reviews.FindAsync(reviewId);
            if (review == null) return false;

            review.IsApproved = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RejectReviewAsync(int reviewId)
        {
            var review = await _context.Reviews.FindAsync(reviewId);
            if (review == null) return false;

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            return await _context.Categories
                .Include(c => c.Books)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<bool> CreateCategoryAsync(string name, string description)
        {
            if (await _context.Categories.AnyAsync(c => c.Name == name))
                return false;

            _context.Categories.Add(new Category
            {
                Name = name,
                Description = description
            });

            await _context.SaveChangesAsync();
            return true;
        }
    }

    public class SystemAdminService
    {
        private readonly AppDbContext _context;

        public SystemAdminService(AppDbContext context)
        {
            _context = context;
        }

        public async Task LogAsync(string level, string message, string? exception = null, string? userId = null)
        {
            _context.SystemLogs.Add(new SystemLog
            {
                Level = level,
                Message = message,
                Exception = exception,
                UserId = userId
            });

            await _context.SaveChangesAsync();
        }

        public async Task<List<SystemLog>> GetRecentLogsAsync(int count = 100)
        {
            return await _context.SystemLogs
                .Include(sl => sl.User)
                .OrderByDescending(sl => sl.CreatedAt)
                .Take(count)
                .ToListAsync();
        }

        public async Task<SystemHealth> GetSystemHealthAsync()
        {
            var totalBooks = await _context.Books.CountAsync();
            var totalUsers = await _context.Users.CountAsync();
            var totalOrders = await _context.Orders.CountAsync();
            var errorLogs = await _context.SystemLogs
                .CountAsync(sl => sl.Level == "Error" && sl.CreatedAt >= DateTime.Now.AddHours(-24));

            return new SystemHealth
            {
                TotalBooks = totalBooks,
                TotalUsers = totalUsers,
                TotalOrders = totalOrders,
                ErrorsLast24Hours = errorLogs,
                DatabaseStatus = "Healthy",
                LastBackup = DateTime.Now.AddDays(-1) // Mock data
            };
        }
    }

    // Data Transfer Objects
    public class SalesReport
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalOrders { get; set; }
        public decimal AverageOrderValue { get; set; }
        public List<CategorySales> TopCategories { get; set; } = new();
        public List<BookSales> TopBooks { get; set; } = new();
    }

    public class CategorySales
    {
        public string Category { get; set; } = "";
        public decimal Revenue { get; set; }
    }

    public class BookSales
    {
        public Book Book { get; set; } = null!;
        public int Quantity { get; set; }
        public decimal Revenue { get; set; }
    }

    public class CustomerAnalytics
    {
        public int TotalCustomers { get; set; }
        public int ActiveCustomers { get; set; }
        public decimal AverageLifetimeValue { get; set; }
        public List<CustomerValue> TopCustomers { get; set; } = new();
    }

    public class CustomerValue
    {
        public string UserId { get; set; } = "";
        public decimal TotalSpent { get; set; }
    }

    public class UserInfo
    {
        public ApplicationUser User { get; set; } = null!;
        public List<string> Roles { get; set; } = new();
        public int OrderCount { get; set; }
        public decimal TotalSpent { get; set; }
        public DateTime? LastLoginDate { get; set; }
    }

    public class SystemHealth
    {
        public int TotalBooks { get; set; }
        public int TotalUsers { get; set; }
        public int TotalOrders { get; set; }
        public int ErrorsLast24Hours { get; set; }
        public string DatabaseStatus { get; set; } = "";
        public DateTime LastBackup { get; set; }
    }
}