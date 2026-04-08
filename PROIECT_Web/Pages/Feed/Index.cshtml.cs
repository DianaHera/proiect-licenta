using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FoodWorld.Data;
using FoodWorld.Models;

namespace FoodWorld.Pages.Feed
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly FoodWorldContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public IndexModel(FoodWorldContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [BindProperty(SupportsGet = true)]
        public string Type { get; set; } = "all";

        [BindProperty(SupportsGet = true)]
        public string Sort { get; set; } = "recent";

        public IList<FeedItemViewModel> Items { get; set; } = new List<FeedItemViewModel>();

        public class FeedItemViewModel
        {
            public string ItemType { get; set; } = "recipe";
            public int ItemId { get; set; }
            public string Title { get; set; } = "";
            public string AuthorName { get; set; } = "";
            public DateTime PublishedAt { get; set; }

            public double RatingAvg { get; set; }
            public int CommentsCount { get; set; }

            public string BadgeText => ItemType == "recipe" ? "Rețetă" : "Lecție";
            public string BadgeClass => ItemType == "recipe" ? "bg-primary" : "bg-success";
            public string DetailsPage => ItemType == "recipe" ? "/Retete/Details" : "/Lectii/Details";
        }

        public async Task OnGetAsync()
        {
            var currentUserId = _userManager.GetUserId(User);

            var followedIds = await _context.Follows
                .Where(f => f.FollowerId == currentUserId)
                .Select(f => f.FolloweeId)
                .ToListAsync();

            if (!followedIds.Any())
                return;

            Type = (Type ?? "all").ToLowerInvariant();
            Sort = (Sort ?? "recent").ToLowerInvariant();

            IQueryable<FeedItemViewModel> recipesQuery =
                _context.Retete
                    .Where(r => r.UserId != null && followedIds.Contains(r.UserId))
                    .Select(r => new FeedItemViewModel
                    {
                        ItemType = "recipe",
                        ItemId = r.Id,
                        Title = r.Titlu ?? "",
                        AuthorName = r.User != null && !string.IsNullOrEmpty(r.User.DisplayName)
                            ? r.User.DisplayName
                            : (r.User != null ? r.User.Email ?? "Unknown" : "Unknown"),
                        PublishedAt = r.DataPublicare,
                        RatingAvg = _context.Ratinguri
                            .Where(rt => rt.RetetaId == r.Id)
                            .Select(rt => (double?)rt.Valoare)
                            .Average() ?? 0.0,
                        CommentsCount = _context.Comentarii
                            .Count(c => c.RetetaId == r.Id)
                    });

            IQueryable<FeedItemViewModel> lessonsQuery =
                _context.Lectii
                    .Where(l => l.UserId != null && followedIds.Contains(l.UserId))
                    .Select(l => new FeedItemViewModel
                    {
                        ItemType = "lesson",
                        ItemId = l.Id,
                        Title = l.Titlu ?? "",
                        AuthorName = l.User != null && !string.IsNullOrEmpty(l.User.DisplayName)
                            ? l.User.DisplayName
                            : (l.User != null ? l.User.Email ?? "Unknown" : "Unknown"),
                        PublishedAt = l.DataPublicare,
                        RatingAvg = _context.Ratinguri
                            .Where(rt => rt.LectieId == l.Id)
                            .Select(rt => (double?)rt.Valoare)
                            .Average() ?? 0.0,
                        CommentsCount = _context.Comentarii
                            .Count(c => c.LectieId == l.Id)
                    });

            IQueryable<FeedItemViewModel> query = Type switch
            {
                "recipe" => recipesQuery,
                "lesson" => lessonsQuery,
                _ => recipesQuery.Concat(lessonsQuery)
            };

            query = Sort switch
            {
                "oldest" => query.OrderBy(x => x.PublishedAt).ThenBy(x => x.ItemType),

                "rating_desc" => query
                    .OrderByDescending(x => x.RatingAvg)
                    .ThenByDescending(x => x.PublishedAt),

                "rating_asc" => query
                    .OrderBy(x => x.RatingAvg)
                    .ThenByDescending(x => x.PublishedAt),

                "comments_desc" => query
                    .OrderByDescending(x => x.CommentsCount)
                    .ThenByDescending(x => x.PublishedAt),

                "comments_asc" => query
                    .OrderBy(x => x.CommentsCount)
                    .ThenByDescending(x => x.PublishedAt),

                _ => query
                    .OrderByDescending(x => x.PublishedAt)
                    .ThenBy(x => x.ItemType)
            };

            Items = await query.ToListAsync();
        }
    }
}