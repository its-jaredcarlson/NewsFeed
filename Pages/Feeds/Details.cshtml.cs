using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using NewsFeed.Data;
using NewsFeed.Models;
using System.Threading.Tasks;

namespace NewsFeed.Pages.Feeds
{
    [Authorize]
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public DetailsModel(ApplicationDbContext db) => _db = db;

        public Feed? Feed { get; set; }

        public async Task OnGetAsync(int id)
        {
            Feed = await _db.Feeds
                .Include(f => f.Subscriptions)
                .FirstOrDefaultAsync(f => f.Id == id);
        }
    }
}