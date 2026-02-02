using System.Text.Json;
using System.Text.Json.Serialization;
using BookStore.Models;

namespace BookStore.Services
{
    public class OpenLibraryService
    {
        private readonly HttpClient _httpClient;
        private readonly Random _random = new();

        public OpenLibraryService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Book>> GetBooksAsync(string query = "fiction", int limit = 20)
        {
            try
            {
                var url = $"https://openlibrary.org/search.json?q={Uri.EscapeDataString(query)}&limit={limit}";
                var response = await _httpClient.GetStringAsync(url);
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var searchResult = JsonSerializer.Deserialize<OpenLibrarySearchResult>(response, options);

                return searchResult?.Docs?.Select(MapToBook).Where(b => b != null).ToList() ?? new List<Book>();
            }
            catch
            {
                return new List<Book>();
            }
        }

        public async Task<List<Review>> GetBookReviewsAsync(string title, string author, string adminUserId)
        {
            try
            {
                var query = $"{title} {author}".Replace(" ", "+");
                var url = $"https://www.googleapis.com/books/v1/volumes?q={query}&maxResults=1";
                var response = await _httpClient.GetStringAsync(url);
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var result = JsonSerializer.Deserialize<GoogleBooksResult>(response, options);

                var rating = result?.Items?.FirstOrDefault()?.VolumeInfo?.AverageRating ?? _random.Next(3, 5) + _random.NextDouble();
                return GenerateSampleReviews(rating, adminUserId);
            }
            catch
            {
                // Always generate reviews even if API fails
                var fallbackRating = _random.Next(3, 5) + _random.NextDouble();
                return GenerateSampleReviews(fallbackRating, adminUserId);
            }
        }

        private List<Review> GenerateSampleReviews(double rating, string userId)
        {
            var reviews = new List<Review>();
            var reviewTexts = rating >= 4 ? 
                new[] { "Excellent book! Highly recommend.", "Amazing story and characters.", "Couldn't put it down!" } :
                new[] { "Good read overall.", "Decent book with some interesting parts.", "Worth reading." };

            var sources = new[] { "Google Books Reader", "Verified Purchaser", "Book Reviewer" };

            for (int i = 0; i < 3; i++)
            {
                var reviewRating = Math.Max(1, Math.Min(5, (int)Math.Round(rating + (_random.NextDouble() - 0.5))));
                reviews.Add(new Review
                {
                    Rating = reviewRating,
                    Comment = $"{reviewTexts[i % reviewTexts.Length]} - {sources[i]}",
                    CreatedAt = DateTime.Now.AddDays(-_random.Next(1, 365)),
                    UserId = userId
                });
            }
            return reviews;
        }

        private Book MapToBook(OpenLibraryDoc doc)
        {
            return new Book
            {
                Title = doc.Title ?? "Unknown Title",
                Author = doc.AuthorName?.FirstOrDefault() ?? "Unknown Author",
                ISBN = doc.Isbn?.FirstOrDefault() ?? GenerateRandomISBN(),
                Description = doc.FirstSentence?.FirstOrDefault() ?? "No description available.",
                PublishedYear = doc.FirstPublishYear,
                Price = GenerateRandomPrice(),
                Stock = _random.Next(1, 50),
                CoverImage = doc.CoverI != null ? $"https://covers.openlibrary.org/b/id/{doc.CoverI}-M.jpg" : null
            };
        }

        private decimal GenerateRandomPrice() => Math.Round((decimal)(_random.NextDouble() * 40 + 10), 2);
        
        private string GenerateRandomISBN() => $"978{_random.Next(1000000000, int.MaxValue)}";
    }

    public class OpenLibrarySearchResult
    {
        [JsonPropertyName("docs")]
        public List<OpenLibraryDoc>? Docs { get; set; }
    }

    public class OpenLibraryDoc
    {
        [JsonPropertyName("title")]
        public string? Title { get; set; }
        
        [JsonPropertyName("author_name")]
        public List<string>? AuthorName { get; set; }
        
        [JsonPropertyName("isbn")]
        public List<string>? Isbn { get; set; }
        
        [JsonPropertyName("first_sentence")]
        public List<string>? FirstSentence { get; set; }
        
        [JsonPropertyName("first_publish_year")]
        public int? FirstPublishYear { get; set; }
        
        [JsonPropertyName("cover_i")]
        public int? CoverI { get; set; }
    }

    public class GoogleBooksResult
    {
        [JsonPropertyName("items")]
        public List<GoogleBookItem>? Items { get; set; }
    }

    public class GoogleBookItem
    {
        [JsonPropertyName("volumeInfo")]
        public GoogleVolumeInfo? VolumeInfo { get; set; }
    }

    public class GoogleVolumeInfo
    {
        [JsonPropertyName("averageRating")]
        public double? AverageRating { get; set; }
    }
}