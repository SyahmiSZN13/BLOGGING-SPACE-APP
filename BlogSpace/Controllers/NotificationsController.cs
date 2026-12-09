using BlogSpace.Data;
using BlogSpace.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlogSpace.Controllers;

[Authorize]
public class NotificationsController(
    ApplicationDbContext db,
    UserManager<ApplicationUser> users) : Controller
{
    public async Task<IActionResult> Index()
    {
        var userId = users.GetUserId(User)!;
        var items = await db.Notifications
            .Where(n => n.RecipientId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();

        foreach (var item in items.Where(x => !x.IsRead)) item.IsRead = true;
        await db.SaveChangesAsync();
        return View(items);
    }
}
