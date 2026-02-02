using System.Text;
using System.Text.Json;
using BookStore.Models;

namespace BookStore.Services
{
    public class AzureMLService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly string _endpoint;

        public AzureMLService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration["AzureML:ApiKey"] ?? "";
            _endpoint = configuration["AzureML:Endpoint"] ?? "";
        }

        // Sentiment analysis for book reviews
        public async Task<double> AnalyzeReviewSentimentAsync(string reviewText)
        {
            try
            {
                var requestBody = new
                {
                    documents = new[]
                    {
                        new { id = "1", text = reviewText }
                    }
                };

                var json = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", _apiKey);

                var response = await _httpClient.PostAsync($"{_endpoint}/text/analytics/v3.1/sentiment", content);
                var responseContent = await response.Content.ReadAsStringAsync();

                // Parse response and return sentiment score (0-1)
                var result = JsonSerializer.Deserialize<SentimentResponse>(responseContent);
                return result?.Documents?.FirstOrDefault()?.ConfidenceScores?.Positive ?? 0.5;
            }
            catch
            {
                return 0.5; // Neutral sentiment on error
            }
        }

        // Text similarity for book recommendations
        public async Task<double> CalculateBookSimilarityAsync(string book1Description, string book2Description)
        {
            try
            {
                var requestBody = new
                {
                    text1 = book1Description,
                    text2 = book2Description
                };

                var json = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", _apiKey);

                var response = await _httpClient.PostAsync($"{_endpoint}/similarity", content);
                var responseContent = await response.Content.ReadAsStringAsync();

                var result = JsonSerializer.Deserialize<SimilarityResponse>(responseContent);
                return result?.Similarity ?? 0.0;
            }
            catch
            {
                return 0.0;
            }
        }

        // Price prediction based on book features
        public async Task<decimal> PredictOptimalPriceAsync(Book book)
        {
            try
            {
                var features = new
                {
                    category = book.Category?.Name ?? "Unknown",
                    author = book.Author,
                    publishedYear = book.PublishedYear ?? 2020,
                    averageRating = book.AverageRating,
                    reviewCount = book.Reviews.Count
                };

                var json = JsonSerializer.Serialize(features);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");

                var response = await _httpClient.PostAsync($"{_endpoint}/price-prediction", content);
                var responseContent = await response.Content.ReadAsStringAsync();

                var result = JsonSerializer.Deserialize<PricePredictionResponse>(responseContent);
                return (decimal)(result?.PredictedPrice ?? (double)book.Price);
            }
            catch
            {
                return book.Price; // Return current price on error
            }
        }
    }

    public class SentimentResponse
    {
        public SentimentDocument[]? Documents { get; set; }
    }

    public class SentimentDocument
    {
        public ConfidenceScores? ConfidenceScores { get; set; }
    }

    public class ConfidenceScores
    {
        public double Positive { get; set; }
        public double Negative { get; set; }
        public double Neutral { get; set; }
    }

    public class SimilarityResponse
    {
        public double Similarity { get; set; }
    }

    public class PricePredictionResponse
    {
        public double PredictedPrice { get; set; }
    }
}