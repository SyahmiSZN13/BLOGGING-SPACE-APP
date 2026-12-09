using BlogSpace.Data;
using BlogSpace.Models;
using BlogSpace.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlogSpace.Controllers;

public class HomeController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? q, int page = 1)
    {
        const int pageSize = 6;
        page = Math.Max(1, page);

        IQueryable<Post> query = db.Posts
            .AsNoTracking()
            .Where(p => p.IsPublished)
            .Include(p => p.Author)
            .Include(p => p.Likes)
            .Include(p => p.Comments)
            .Include(p => p.PostTags).ThenInclude(pt => pt.Tag)
            .OrderByDescending(p => p.CreatedAt);

        if (!string.IsNullOrWhiteSpace(q))
        {
            q = q.Trim();
            query = query.Where(p => p.Title.Contains(q) ||
                                     p.Excerpt.Contains(q) ||
                                     p.Content.Contains(q) ||
                                     p.PostTags.Any(pt => pt.Tag!.Name.Contains(q)));
        }

        var total = await query.CountAsync();
        var posts = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        ViewBag.Query = q;
        return View(new PagedResult<Post>
        {
            Items = posts,
            Page = page,
            PageSize = pageSize,
            TotalItems = total
        });
    }

    public IActionResult Error() => View();
}
