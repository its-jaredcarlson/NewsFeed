using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NewsFeed.Data;
using NewsFeed.Models;
using System.Threading.Tasks;

namespace NewsFeed.Pages.Feeds
{
    [Authorize]
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public DeleteModel(ApplicationDbContext db) => _db = db;

        [BindProperty]
        public Feed? Feed { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Feed = await _db.Feeds.FindAsync(id);
            if (Feed == null) return NotFound();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Feed == null) return BadRequest();

            var feed = await _db.Feeds.FindAsync(Feed.Id);
            if (feed == null) return NotFound();

            _db.Feeds.Remove(feed);
            await _db.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}