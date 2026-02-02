using System.ComponentModel.DataAnnotations;

namespace BookStore.Models
{
    public class SupportTicket
    {
        public int Id { get; set; }
        public string UserId { get; set; } = "";
        public ApplicationUser User { get; set; } = null!;
        public string Subject { get; set; } = "";
        public string Message { get; set; } = "";
        public string Status { get; set; } = "Open"; // Open, InProgress, Resolved, Closed
        public string Priority { get; set; } = "Medium"; // Low, Medium, High, Critical
        public string? AdminResponse { get; set; }
        public string? AssignedToId { get; set; }
        public ApplicationUser? AssignedTo { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? ResolvedAt { get; set; }
    }

    public class FAQ
    {
        public int Id { get; set; }
        public string Question { get; set; } = "";
        public string Answer { get; set; } = "";
        public string Category { get; set; } = "";
        public bool IsActive { get; set; } = true;
        public int DisplayOrder { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public class NewsletterSubscriber
    {
        public int Id { get; set; }
        public string Email { get; set; } = "";
        public bool IsActive { get; set; } = true;
        public DateTime SubscribedAt { get; set; } = DateTime.Now;
        public DateTime? UnsubscribedAt { get; set; }
    }

    public class EmailCampaign
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Subject { get; set; } = "";
        public string Content { get; set; } = "";
        public string Status { get; set; } = "Draft"; // Draft, Scheduled, Sent
        public DateTime? ScheduledAt { get; set; }
        public DateTime? SentAt { get; set; }
        public int RecipientCount { get; set; }
        public int OpenCount { get; set; }
        public int ClickCount { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public class SystemLog
    {
        public int Id { get; set; }
        public string Level { get; set; } = ""; // Info, Warning, Error, Critical
        public string Message { get; set; } = "";
        public string? Exception { get; set; }
        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }
        public string? IPAddress { get; set; }
        public string? UserAgent { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public class Supplier
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string ContactEmail { get; set; } = "";
        public string ContactPhone { get; set; } = "";
        public string Address { get; set; } = "";
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public List<PurchaseOrder> PurchaseOrders { get; set; } = new();
    }

    public class PurchaseOrder
    {
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public Supplier Supplier { get; set; } = null!;
        public string Status { get; set; } = "Pending"; // Pending, Ordered, Received, Cancelled
        public decimal TotalAmount { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public DateTime? ExpectedDelivery { get; set; }
        public DateTime? ReceivedDate { get; set; }
        public List<PurchaseOrderItem> Items { get; set; } = new();
    }

    public class PurchaseOrderItem
    {
        public int Id { get; set; }
        public int PurchaseOrderId { get; set; }
        public PurchaseOrder PurchaseOrder { get; set; } = null!;
        public int BookId { get; set; }
        public Book Book { get; set; } = null!;
        public int Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public decimal TotalCost => Quantity * UnitCost;
    }

    public class PromotionalBanner
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string ImageUrl { get; set; } = "";
        public string LinkUrl { get; set; } = "";
        public string Position { get; set; } = "Homepage"; // Homepage, Category, Product
        public bool IsActive { get; set; } = true;
        public DateTime StartDate { get; set; } = DateTime.Now;
        public DateTime EndDate { get; set; } = DateTime.Now.AddDays(30);
        public int DisplayOrder { get; set; }
        public int ClickCount { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public class RefundRequest
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;
        public string Reason { get; set; } = "";
        public decimal RefundAmount { get; set; }
        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected, Processed
        public string? AdminNotes { get; set; }
        public DateTime RequestDate { get; set; } = DateTime.Now;
        public DateTime? ProcessedDate { get; set; }
    }
}