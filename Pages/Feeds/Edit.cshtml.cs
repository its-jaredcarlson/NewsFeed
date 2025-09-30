using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using NewsFeed.Data;
using NewsFeed.Models;
using System.Threading.Tasks;

namespace NewsFeed.Pages.Feeds
{
    [Authorize]
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public EditModel(ApplicationDbContext db) => _db = db;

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
            if (!ModelState.IsValid) return Page();
            if (Feed == null) return BadRequest();

            var feed = await _db.Feeds.FindAsync(Feed!.Id);
            if (feed == null) return NotFound();

            feed.Title = Feed!.Title;
            feed.Description = Feed!.Description;
            await _db.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}