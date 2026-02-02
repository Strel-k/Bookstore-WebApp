using BookStore.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BookStore.Models;

namespace BookStore.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class ContentManagementModel : PageModel
    {
        private readonly ContentManagementService _contentService;

        public ContentManagementModel(ContentManagementService contentService)
        {
            _contentService = contentService;
        }

        public List<Review> PendingReviews { get; set; } = new();
        public List<Category> Categories { get; set; } = new();

        [BindProperty]
        public string NewCategoryName { get; set; } = "";

        [BindProperty]
        public string NewCategoryDescription { get; set; } = "";

        public async Task OnGetAsync()
        {
            await LoadDataAsync();
        }

        public async Task<IActionResult> OnPostApproveReviewAsync(int reviewId)
        {
            var success = await _contentService.ApproveReviewAsync(reviewId);
            if (success)
            {
                TempData["SuccessMessage"] = "Review approved successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to approve review!";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostRejectReviewAsync(int reviewId)
        {
            var success = await _contentService.RejectReviewAsync(reviewId);
            if (success)
            {
                TempData["SuccessMessage"] = "Review rejected and deleted!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to reject review!";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostCreateCategoryAsync()
        {
            if (string.IsNullOrWhiteSpace(NewCategoryName))
            {
                TempData["ErrorMessage"] = "Category name is required!";
                return RedirectToPage();
            }

            var success = await _contentService.CreateCategoryAsync(NewCategoryName, NewCategoryDescription);
            if (success)
            {
                TempData["SuccessMessage"] = "Category created successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Category already exists or failed to create!";
            }

            return RedirectToPage();
        }

        private async Task LoadDataAsync()
        {
            PendingReviews = await _contentService.GetPendingReviewsAsync();
            Categories = await _contentService.GetAllCategoriesAsync();
        }
    }
}