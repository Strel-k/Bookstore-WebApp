namespace BookStore.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = ""; // Credit Card, PayPal, etc.
        public string Status { get; set; } = "Pending"; // Pending, Completed, Failed
        public string TransactionId { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? ProcessedAt { get; set; }
        
        public Order? Order { get; set; }
    }
}