using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using BookStore.Models;

namespace BookStore.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Book> Books => Set<Book>();
        public DbSet<CartItem> CartItems => Set<CartItem>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Review> Reviews => Set<Review>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<Wishlist> Wishlists => Set<Wishlist>();
        public DbSet<Coupon> Coupons => Set<Coupon>();
        public DbSet<RecentlyViewed> RecentlyViewed => Set<RecentlyViewed>();
        public DbSet<Payment> Payments => Set<Payment>();
        
        // Admin Models
        public DbSet<SupportTicket> SupportTickets => Set<SupportTicket>();
        public DbSet<FAQ> FAQs => Set<FAQ>();
        public DbSet<NewsletterSubscriber> NewsletterSubscribers => Set<NewsletterSubscriber>();
        public DbSet<EmailCampaign> EmailCampaigns => Set<EmailCampaign>();
        public DbSet<SystemLog> SystemLogs => Set<SystemLog>();
        public DbSet<Supplier> Suppliers => Set<Supplier>();
        public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
        public DbSet<PurchaseOrderItem> PurchaseOrderItems => Set<PurchaseOrderItem>();
        public DbSet<PromotionalBanner> PromotionalBanners => Set<PromotionalBanner>();
        public DbSet<RefundRequest> RefundRequests => Set<RefundRequest>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            modelBuilder.Entity<Book>()
                .Property(b => b.Price)
                .HasPrecision(18, 2);
            
            modelBuilder.Entity<Book>()
                .Property(b => b.OriginalPrice)
                .HasPrecision(18, 2);
            
            modelBuilder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasPrecision(18, 2);
            
            modelBuilder.Entity<Order>()
                .Property(o => o.DiscountAmount)
                .HasPrecision(18, 2);
            
            modelBuilder.Entity<OrderItem>()
                .Property(oi => oi.Price)
                .HasPrecision(18, 2);
            
            modelBuilder.Entity<Coupon>()
                .Property(c => c.DiscountAmount)
                .HasPrecision(18, 2);
            
            modelBuilder.Entity<Coupon>()
                .Property(c => c.DiscountPercentage)
                .HasPrecision(5, 2);
            
            modelBuilder.Entity<Payment>()
                .Property(p => p.Amount)
                .HasPrecision(18, 2);
            
            modelBuilder.Entity<PurchaseOrder>()
                .Property(po => po.TotalAmount)
                .HasPrecision(18, 2);
            
            modelBuilder.Entity<PurchaseOrderItem>()
                .Property(poi => poi.UnitCost)
                .HasPrecision(18, 2);
            
            modelBuilder.Entity<RefundRequest>()
                .Property(rr => rr.RefundAmount)
                .HasPrecision(18, 2);
            
            // Unique constraints
            modelBuilder.Entity<Coupon>()
                .HasIndex(c => c.Code)
                .IsUnique();
            
            modelBuilder.Entity<Wishlist>()
                .HasIndex(w => new { w.UserId, w.BookId })
                .IsUnique();
            
            modelBuilder.Entity<NewsletterSubscriber>()
                .HasIndex(ns => ns.Email)
                .IsUnique();
            
            // Configure relationships
            modelBuilder.Entity<SupportTicket>()
                .HasOne(st => st.User)
                .WithMany(u => u.SupportTickets)
                .HasForeignKey(st => st.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            
            modelBuilder.Entity<SupportTicket>()
                .HasOne(st => st.AssignedTo)
                .WithMany()
                .HasForeignKey(st => st.AssignedToId)
                .OnDelete(DeleteBehavior.SetNull);
            
            modelBuilder.Entity<SystemLog>()
                .HasOne(sl => sl.User)
                .WithMany()
                .HasForeignKey(sl => sl.UserId)
                .OnDelete(DeleteBehavior.SetNull);
            
            modelBuilder.Entity<PurchaseOrderItem>()
                .HasOne(poi => poi.PurchaseOrder)
                .WithMany(po => po.Items)
                .HasForeignKey(poi => poi.PurchaseOrderId)
                .OnDelete(DeleteBehavior.Cascade);
            
            modelBuilder.Entity<PurchaseOrderItem>()
                .HasOne(poi => poi.Book)
                .WithMany()
                .HasForeignKey(poi => poi.BookId)
                .OnDelete(DeleteBehavior.Restrict);
            
            modelBuilder.Entity<RefundRequest>()
                .HasOne(rr => rr.Order)
                .WithMany()
                .HasForeignKey(rr => rr.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
