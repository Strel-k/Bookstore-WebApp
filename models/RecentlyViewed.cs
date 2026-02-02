namespace BookStore.Models
{
    public class RecentlyViewed
    {
        public int Id { get; set; }
        public string UserId { get; set; } = "";
        public int BookId { get; set; }
        public DateTime ViewedAt { get; set; } = DateTime.Now;
        
        public ApplicationUser? User { get; set; }
        public Book? Book { get; set; }
    }
}