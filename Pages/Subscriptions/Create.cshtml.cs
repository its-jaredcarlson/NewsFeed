using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NewsFeed.Data;
using NewsFeed.Models;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace NewsFeed.Pages.Subscriptions
{
    [Authorize]
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public CreateModel(ApplicationDbContext db, UserManager<IdentityUser> userManager) => (_db, _userManager) = (db, userManager);

        [BindProperty]
        public Subscription Subscription { get; set; } = new Subscription();

        public int FeedId { get; set; }

        public void OnGet(int feedId)
        {
            FeedId = feedId;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var user = await _userManager.GetUserAsync(User);
            Subscription.UserId = user?.Id ?? string.Empty;
            _db.Subscriptions.Add(Subscription);
            await _db.SaveChangesAsync();
            return RedirectToPage("/Feeds/Details", new { id = Subscription.FeedId });
        }
    }
}