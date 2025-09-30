using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using NewsFeed.Data;
using NewsFeed.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace NewsFeed.Pages.Subscriptions
{
    [Authorize]
    public class MySubscriptionsModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public MySubscriptionsModel(ApplicationDbContext db, UserManager<IdentityUser> userManager) => (_db, _userManager) = (db, userManager);

        public List<Subscription> Subscriptions { get; set; } = new();

        public async Task OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            var userId = user?.Id ?? string.Empty;
            Subscriptions = await _db.Subscriptions
                .Include(s => s.Feed)
                .Where(s => s.UserId == userId)
                .ToListAsync();
        }
    }
}