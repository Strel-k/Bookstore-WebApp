namespace BookStore.Models
{
    public class Review
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public Book Book { get; set; } = null!;
        public string UserId { get; set; } = "";
        public ApplicationUser User { get; set; } = null!;
        public int Rating { get; set; }
        public string Comment { get; set; } = "";
        public bool IsApproved { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
