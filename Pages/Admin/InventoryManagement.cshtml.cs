using BookStore.Data;
using BookStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Pages.Admin
{
    [Authorize(Roles = "Admin,Manager")]
    public class InventoryManagementModel : PageModel
    {
        private readonly AppDbContext _context;

        public InventoryManagementModel(AppDbContext context)
        {
            _context = context;
        }

        public List<Supplier> Suppliers { get; set; } = new();
        public List<PurchaseOrder> PurchaseOrders { get; set; } = new();
        public List<Book> LowStockBooks { get; set; } = new();

        [BindProperty]
        public SupplierForm NewSupplier { get; set; } = new();

        [BindProperty]
        public PurchaseOrderForm NewPurchaseOrder { get; set; } = new();

        public async Task OnGetAsync()
        {
            await LoadDataAsync();
        }

        public async Task<IActionResult> OnPostCreateSupplierAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadDataAsync();
                return Page();
            }

            var supplier = new Supplier
            {
                Name = NewSupplier.Name,
                ContactEmail = NewSupplier.ContactEmail,
                ContactPhone = NewSupplier.ContactPhone,
                Address = NewSupplier.Address
            };

            _context.Suppliers.Add(supplier);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Supplier created successfully!";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostCreatePurchaseOrderAsync()
        {
            var supplier = await _context.Suppliers.FindAsync(NewPurchaseOrder.SupplierId);
            if (supplier == null)
            {
                TempData["ErrorMessage"] = "Invalid supplier selected!";
                return RedirectToPage();
            }

            var purchaseOrder = new PurchaseOrder
            {
                SupplierId = NewPurchaseOrder.SupplierId,
                TotalAmount = NewPurchaseOrder.TotalAmount,
                ExpectedDelivery = NewPurchaseOrder.ExpectedDelivery
            };

            _context.PurchaseOrders.Add(purchaseOrder);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Purchase order created successfully!";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostUpdateOrderStatusAsync(int orderId, string status)
        {
            var order = await _context.PurchaseOrders.FindAsync(orderId);
            if (order == null) return NotFound();

            order.Status = status;
            if (status == "Received")
            {
                order.ReceivedDate = DateTime.Now;
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Purchase order #{orderId} status updated to {status}";
            return RedirectToPage();
        }

        private async Task LoadDataAsync()
        {
            Suppliers = await _context.Suppliers
                .OrderBy(s => s.Name)
                .ToListAsync();

            PurchaseOrders = await _context.PurchaseOrders
                .Include(po => po.Supplier)
                .OrderByDescending(po => po.OrderDate)
                .Take(20)
                .ToListAsync();

            LowStockBooks = await _context.Books
                .Where(b => b.Stock <= b.LowStockThreshold)
                .OrderBy(b => b.Stock)
                .Take(10)
                .ToListAsync();
        }
    }

    public class SupplierForm
    {
        public string Name { get; set; } = "";
        public string ContactEmail { get; set; } = "";
        public string ContactPhone { get; set; } = "";
        public string Address { get; set; } = "";
    }

    public class PurchaseOrderForm
    {
        public int SupplierId { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime ExpectedDelivery { get; set; } = DateTime.Now.AddDays(7);
    }
}