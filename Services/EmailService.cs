namespace BookStore.Services
{
    public class EmailService
    {
        public async Task SendOrderConfirmationAsync(string email, string orderNumber, decimal total)
        {
            // Mock email sending - in real app would use SendGrid, SMTP, etc.
            await Task.Delay(100);
            Console.WriteLine($"Email sent to {email}: Order #{orderNumber} confirmed for ${total:F2}");
        }

        public async Task SendShippingNotificationAsync(string email, string orderNumber, string trackingNumber)
        {
            await Task.Delay(100);
            Console.WriteLine($"Email sent to {email}: Order #{orderNumber} shipped. Tracking: {trackingNumber}");
        }

        public async Task SendLowStockAlertAsync(string adminEmail, string bookTitle, int currentStock)
        {
            await Task.Delay(100);
            Console.WriteLine($"Low stock alert sent to {adminEmail}: {bookTitle} has only {currentStock} items left");
        }

        public async Task SendWelcomeEmailAsync(string email, string fullName)
        {
            await Task.Delay(100);
            Console.WriteLine($"Welcome email sent to {email} for {fullName}");
        }
    }
}