using BookStore.Data;
using BookStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Pages.Admin
{
    [Authorize(Roles = "Admin,Manager")]
    public class SupportTicketsModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public SupportTicketsModel(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public List<SupportTicket> Tickets { get; set; } = new();
        public List<ApplicationUser> AdminUsers { get; set; } = new();

        [BindProperty]
        public string AdminResponse { get; set; } = "";

        public async Task OnGetAsync()
        {
            Tickets = await _context.SupportTickets
                .Include(st => st.User)
                .Include(st => st.AssignedTo)
                .OrderByDescending(st => st.CreatedAt)
                .ToListAsync();

            AdminUsers = (await _userManager.GetUsersInRoleAsync("Admin"))
                .Concat(await _userManager.GetUsersInRoleAsync("Manager"))
                .ToList();
        }

        public async Task<IActionResult> OnPostUpdateStatusAsync(int ticketId, string status)
        {
            var ticket = await _context.SupportTickets.FindAsync(ticketId);
            if (ticket == null) return NotFound();

            ticket.Status = status;
            if (status == "Resolved")
            {
                ticket.ResolvedAt = DateTime.Now;
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Ticket #{ticketId} status updated to {status}";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostAssignTicketAsync(int ticketId, string assignedToId)
        {
            var ticket = await _context.SupportTickets.FindAsync(ticketId);
            if (ticket == null) return NotFound();

            ticket.AssignedToId = assignedToId;
            ticket.Status = "InProgress";

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Ticket #{ticketId} assigned successfully";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostAddResponseAsync(int ticketId)
        {
            var ticket = await _context.SupportTickets.FindAsync(ticketId);
            if (ticket == null) return NotFound();

            ticket.AdminResponse = AdminResponse;
            ticket.Status = "Resolved";
            ticket.ResolvedAt = DateTime.Now;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Response added and ticket resolved";
            return RedirectToPage();
        }
    }
}