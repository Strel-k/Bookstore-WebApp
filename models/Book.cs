namespace BookStore.Models
{
    public class Book
    {
        public int Id { get; set; }     
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public decimal Price { get; set; }
        public decimal? OriginalPrice { get; set; } // For discount display
        public string ISBN { get; set; } = "";
        public int Stock { get; set; }
        public int LowStockThreshold { get; set; } = 5;
        public string? CoverImage { get; set; }
        public string Description { get; set; } = "";
        public int? PublishedYear { get; set; }
        public int? CategoryId { get; set; }
        public bool IsFeatured { get; set; } = false;
        public int ViewCount { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
        
        public Category? Category { get; set; }
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<Wishlist> Wishlists { get; set; } = new List<Wishlist>();
        public ICollection<RecentlyViewed> RecentlyViewed { get; set; } = new List<RecentlyViewed>();
        
        // Computed properties
        public double AverageRating => Reviews.Any() ? Reviews.Average(r => r.Rating) : 0;
        public bool IsLowStock => Stock <= LowStockThreshold;
        public bool IsOnSale => OriginalPrice.HasValue && OriginalPrice > Price;
    }
}
