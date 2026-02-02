using BookStore.Models;

namespace BookStore.Services
{
    public class PaymentService
    {
        private readonly Random _random = new();

        public async Task<PaymentResult> ProcessPaymentAsync(decimal amount, string paymentMethod, string cardNumber = "")
        {
            // Simulate payment processing delay
            await Task.Delay(1000);

            // Mock payment logic - simulate success/failure
            var success = _random.NextDouble() > 0.1; // 90% success rate

            return new PaymentResult
            {
                IsSuccess = success,
                TransactionId = success ? GenerateTransactionId() : "",
                Message = success ? "Payment processed successfully" : "Payment failed - insufficient funds",
                ProcessedAt = DateTime.Now
            };
        }

        public async Task<bool> RefundPaymentAsync(string transactionId, decimal amount)
        {
            await Task.Delay(500);
            return _random.NextDouble() > 0.05; // 95% success rate for refunds
        }

        private string GenerateTransactionId()
        {
            return $"TXN{DateTime.Now:yyyyMMddHHmmss}{_random.Next(1000, 9999)}";
        }
    }

    public class PaymentResult
    {
        public bool IsSuccess { get; set; }
        public string TransactionId { get; set; } = "";
        public string Message { get; set; } = "";
        public DateTime ProcessedAt { get; set; }
    }
}