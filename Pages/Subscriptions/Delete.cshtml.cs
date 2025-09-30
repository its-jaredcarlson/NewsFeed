using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NewsFeed.Data;
using NewsFeed.Models;
using System.Threading.Tasks;

namespace NewsFeed.Pages.Subscriptions
{
    [Authorize]
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public DeleteModel(ApplicationDbContext db) => _db = db;

        [BindProperty]
        public Subscription? Subscription { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Subscription = await _db.Subscriptions.FindAsync(id);
            if (Subscription == null) return NotFound();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Subscription == null) return BadRequest();

            var subscription = await _db.Subscriptions.FindAsync(Subscription.Id);
            if (subscription == null) return NotFound();

            _db.Subscriptions.Remove(subscription);
            await _db.SaveChangesAsync();
            return RedirectToPage("/Feeds/Details", new { id = subscription.FeedId });
        }
    }
}