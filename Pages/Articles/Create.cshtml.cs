using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using NewsFeed.Data;
using NewsFeed.Models;
using NewsFeed.Services;

namespace NewsFeed.Pages.Articles
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        private readonly EventBus _eventBus;

        public CreateModel(ApplicationDbContext db, EventBus eventBus)
        {
            _db = db;
            _eventBus = eventBus;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Article Article { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _db.Articles.Add(Article);
            await _db.SaveChangesAsync();

            _eventBus.Publish(new ArticleCreatedEvent(Article));

            return RedirectToPage("Index");
        }
    }
}
