using BookStore.Data;
using BookStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Pages
{
    [Authorize]
    public class SupportModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public SupportModel(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public List<SupportTicket> MyTickets { get; set; } = new();

        [BindProperty]
        public TicketForm NewTicket { get; set; } = new();

        public async Task OnGetAsync()
        {
            var userId = _userManager.GetUserId(User);
            if (userId != null)
            {
                MyTickets = await _context.SupportTickets
                    .Where(st => st.UserId == userId)
                    .OrderByDescending(st => st.CreatedAt)
                    .ToListAsync();
            }
        }

        public async Task<IActionResult> OnPostCreateTicketAsync()
        {
            if (!ModelState.IsValid)
            {
                await OnGetAsync();
                return Page();
            }

            var userId = _userManager.GetUserId(User);
            if (userId == null)
                return RedirectToPage("/Account/Login");

            var ticket = new SupportTicket
            {
                UserId = userId,
                Subject = NewTicket.Subject,
                Message = NewTicket.Message,
                Priority = NewTicket.Priority
            };

            _context.SupportTickets.Add(ticket);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Support ticket created successfully! We'll get back to you soon.";
            return RedirectToPage();
        }
    }

    public class TicketForm
    {
        public string Subject { get; set; } = "";
        public string Message { get; set; } = "";
        public string Priority { get; set; } = "Medium";
    }
}