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
    [Authorize]
    public class CheckoutModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly PaymentService _paymentService;
        private readonly EmailService _emailService;

        public CheckoutModel(AppDbContext context, UserManager<ApplicationUser> userManager, 
            PaymentService paymentService, EmailService emailService)
        {
            _context = context;
            _userManager = userManager;
            _paymentService = paymentService;
            _emailService = emailService;
        }

        public List<CartItem> CartItems { get; set; } = new();
        public decimal Subtotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal Total { get; set; }
        public Coupon? AppliedCoupon { get; set; }

        [BindProperty]
        public CheckoutForm Form { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            await LoadCartAsync();
            if (!CartItems.Any())
            {
                TempData["ErrorMessage"] = "Your cart is empty!";
                return RedirectToPage("/Cart");
            }
            return Page();
        }

        public async Task<IActionResult> OnPostApplyCouponAsync()
        {
            await LoadCartAsync();
            
            if (string.IsNullOrEmpty(Form.CouponCode))
            {
                TempData["ErrorMessage"] = "Please enter a coupon code.";
                return Page();
            }

            var coupon = await _context.Coupons
                .FirstOrDefaultAsync(c => c.Code == Form.CouponCode && 
                                         c.IsActive && 
                                         c.ExpiryDate > DateTime.Now &&
                                         c.UsedCount < c.UsageLimit);

            if (coupon == null)
            {
                TempData["ErrorMessage"] = "Invalid or expired coupon code.";
                return Page();
            }

            AppliedCoupon = coupon;
            CalculateTotals();
            TempData["SuccessMessage"] = $"Coupon applied! You saved ${DiscountAmount:F2}";
            return Page();
        }

        public async Task<IActionResult> OnPostProcessOrderAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadCartAsync();
                return Page();
            }

            await LoadCartAsync();
            if (!CartItems.Any())
            {
                TempData["ErrorMessage"] = "Your cart is empty!";
                return RedirectToPage("/Cart");
            }

            // Check stock availability
            foreach (var item in CartItems)
            {
                if (item.Book!.Stock < item.Quantity)
                {
                    TempData["ErrorMessage"] = $"Insufficient stock for {item.Book.Title}. Only {item.Book.Stock} available.";
                    return Page();
                }
            }

            var userId = _userManager.GetUserId(User)!;
            
            // Apply coupon if provided
            if (!string.IsNullOrEmpty(Form.CouponCode))
            {
                var coupon = await _context.Coupons
                    .FirstOrDefaultAsync(c => c.Code == Form.CouponCode && c.IsActive);
                if (coupon != null)
                {
                    AppliedCoupon = coupon;
                }
            }

            CalculateTotals();

            // Process payment
            var paymentResult = await _paymentService.ProcessPaymentAsync(Total, Form.PaymentMethod, Form.CardNumber);
            
            if (!paymentResult.IsSuccess)
            {
                TempData["ErrorMessage"] = $"Payment failed: {paymentResult.Message}";
                return Page();
            }

            // Create order
            var order = new Order
            {
                UserId = userId,
                TotalAmount = Total,
                DiscountAmount = DiscountAmount,
                CouponCode = AppliedCoupon?.Code,
                Status = "Processing",
                ShippingAddress = $"{Form.Address}, {Form.City}, {Form.PostalCode}"
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // Create order items and update stock
            foreach (var cartItem in CartItems)
            {
                _context.OrderItems.Add(new OrderItem
                {
                    OrderId = order.Id,
                    BookId = cartItem.BookId,
                    Quantity = cartItem.Quantity,
                    Price = cartItem.Book!.Price
                });

                // Update stock
                cartItem.Book.Stock -= cartItem.Quantity;
            }

            // Create payment record
            var payment = new Payment
            {
                OrderId = order.Id,
                Amount = Total,
                PaymentMethod = Form.PaymentMethod,
                Status = "Completed",
                TransactionId = paymentResult.TransactionId,
                ProcessedAt = paymentResult.ProcessedAt
            };

            _context.Payments.Add(payment);

            // Update coupon usage
            if (AppliedCoupon != null)
            {
                AppliedCoupon.UsedCount++;
            }

            // Clear cart
            _context.CartItems.RemoveRange(CartItems);
            
            await _context.SaveChangesAsync();

            // Send confirmation email
            var user = await _userManager.GetUserAsync(User);
            await _emailService.SendOrderConfirmationAsync(user!.Email!, order.Id.ToString(), Total);

            TempData["SuccessMessage"] = $"Order placed successfully! Order #: {order.Id}";
            return RedirectToPage("/Orders");
        }

        private async Task LoadCartAsync()
        {
            var userId = _userManager.GetUserId(User)!;
            CartItems = await _context.CartItems
                .Where(c => c.UserId == userId)
                .Include(c => c.Book)
                .ThenInclude(b => b!.Category)
                .ToListAsync();
            
            CalculateTotals();
        }

        private void CalculateTotals()
        {
            Subtotal = CartItems.Sum(c => c.Book!.Price * c.Quantity);
            
            if (AppliedCoupon != null)
            {
                if (AppliedCoupon.DiscountPercentage > 0)
                {
                    DiscountAmount = Subtotal * (AppliedCoupon.DiscountPercentage / 100);
                }
                else
                {
                    DiscountAmount = AppliedCoupon.DiscountAmount;
                }
                DiscountAmount = Math.Min(DiscountAmount, Subtotal);
            }
            
            Total = Subtotal - DiscountAmount;
        }
    }

    public class CheckoutForm
    {
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Address { get; set; } = "";
        public string City { get; set; } = "";
        public string PostalCode { get; set; } = "";
        public string PaymentMethod { get; set; } = "Credit Card";
        public string CardNumber { get; set; } = "";
        public string ExpiryDate { get; set; } = "";
        public string CVV { get; set; } = "";
        public string CouponCode { get; set; } = "";
    }
}