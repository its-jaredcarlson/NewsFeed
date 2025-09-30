using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using NewsFeed.Data;
using NewsFeed.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NewsFeed.Pages.Feeds
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public IndexModel(ApplicationDbContext db) => _db = db;

        public IList<Feed> Feeds { get; set; } = new List<Feed>();

        public async Task OnGetAsync()
        {
            Feeds = await _db.Feeds
                .Include(f => f.Subscriptions)
                .ToListAsync();
        }
    }
}