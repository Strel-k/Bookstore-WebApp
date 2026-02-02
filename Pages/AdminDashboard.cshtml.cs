using BookStore.Data;
using BookStore.Models;
using BookStore.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Pages
{
    [Authorize(Roles = "Admin")]
    public class AdminDashboardModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly EmailService _emailService;

        public AdminDashboardModel(AppDbContext context, UserManager<ApplicationUser> userManager, EmailService emailService)
        {
            _context = context;
            _userManager = userManager;
            _emailService = emailService;
        }

        public DashboardStats Stats { get; set; } = new();
        public List<Book> LowStockBooks { get; set; } = new();
        public List<Order> RecentOrders { get; set; } = new();
        public List<Book> PopularBooks { get; set; } = new();

        [BindProperty]
        public CouponForm NewCoupon { get; set; } = new();

        public async Task OnGetAsync()
        {
            await LoadDashboardDataAsync();
        }

        public async Task<IActionResult> OnPostCreateCouponAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadDashboardDataAsync();
                return Page();
            }

            var existingCoupon = await _context.Coupons
                .FirstOrDefaultAsync(c => c.Code == NewCoupon.Code);

            if (existingCoupon != null)
            {
                TempData["ErrorMessage"] = "Coupon code already exists!";
                await LoadDashboardDataAsync();
                return Page();
            }

            var coupon = new Coupon
            {
                Code = NewCoupon.Code.ToUpper(),
                DiscountAmount = NewCoupon.DiscountAmount,
                DiscountPercentage = NewCoupon.DiscountPercentage,
                ExpiryDate = NewCoupon.ExpiryDate,
                UsageLimit = NewCoupon.UsageLimit
            };

            _context.Coupons.Add(coupon);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Coupon '{coupon.Code}' created successfully!";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostUpdateOrderStatusAsync(int orderId, string status)
        {
            var order = await _context.Orders.Include(o => o.User).FirstOrDefaultAsync(o => o.Id == orderId);
            if (order == null)
            {
                TempData["ErrorMessage"] = "Order not found!";
                return RedirectToPage();
            }

            order.Status = status;
            
            if (status == "Shipped")
            {
                order.ShippedAt = DateTime.Now;
                order.TrackingNumber = GenerateTrackingNumber();
                await _emailService.SendShippingNotificationAsync(order.User.Email!, order.Id.ToString(), order.TrackingNumber);
            }
            else if (status == "Delivered")
            {
                order.DeliveredAt = DateTime.Now;
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Order #{orderId} status updated to {status}";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostToggleBookFeaturedAsync(int bookId)
        {
            var book = await _context.Books.FindAsync(bookId);
            if (book != null)
            {
                book.IsFeatured = !book.IsFeatured;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Book '{book.Title}' featured status updated!";
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostUpdateStockAsync(int bookId, int newStock)
        {
            var book = await _context.Books.FindAsync(bookId);
            if (book != null)
            {
                book.Stock = newStock;
                book.UpdatedAt = DateTime.Now;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Stock updated for '{book.Title}'!";
            }
            return RedirectToPage();
        }

        private async Task LoadDashboardDataAsync()
        {
            var today = DateTime.Today;
            var thisMonth = new DateTime(today.Year, today.Month, 1);

            Stats = new DashboardStats
            {
                TotalBooks = await _context.Books.CountAsync(),
                TotalUsers = await _userManager.Users.CountAsync(),
                TotalOrders = await _context.Orders.CountAsync(),
                TodayOrders = await _context.Orders.CountAsync(o => o.OrderDate.Date == today),
                MonthlyRevenue = await _context.Orders
                    .Where(o => o.OrderDate >= thisMonth && o.Status != "Cancelled")
                    .SumAsync(o => o.TotalAmount),
                PendingOrders = await _context.Orders.CountAsync(o => o.Status == "Pending"),
                LowStockCount = await _context.Books.CountAsync(b => b.Stock <= b.LowStockThreshold)
            };

            LowStockBooks = await _context.Books
                .Where(b => b.Stock <= b.LowStockThreshold)
                .Include(b => b.Category)
                .OrderBy(b => b.Stock)
                .Take(10)
                .ToListAsync();

            RecentOrders = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Book)
                .OrderByDescending(o => o.OrderDate)
                .Take(10)
                .ToListAsync();

            PopularBooks = await _context.Books
                .Include(b => b.Category)
                .Include(b => b.Reviews)
                .OrderByDescending(b => b.ViewCount)
                .Take(10)
                .ToListAsync();

            // Send low stock alerts
            foreach (var book in LowStockBooks.Where(b => b.Stock <= 2))
            {
                await _emailService.SendLowStockAlertAsync("admin@bookstore.com", book.Title, book.Stock);
            }
        }

        private string GenerateTrackingNumber()
        {
            return $"TRK{DateTime.Now:yyyyMMdd}{new Random().Next(1000, 9999)}";
        }
    }

    public class DashboardStats
    {
        public int TotalBooks { get; set; }
        public int TotalUsers { get; set; }
        public int TotalOrders { get; set; }
        public int TodayOrders { get; set; }
        public decimal MonthlyRevenue { get; set; }
        public int PendingOrders { get; set; }
        public int LowStockCount { get; set; }
    }

    public class CouponForm
    {
        public string Code { get; set; } = "";
        public decimal DiscountAmount { get; set; }
        public decimal DiscountPercentage { get; set; }
        public DateTime ExpiryDate { get; set; } = DateTime.Now.AddDays(30);
        public int UsageLimit { get; set; } = 100;
    }
}