using BlogSpace.Data;
using BlogSpace.Models;
using BlogSpace.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlogSpace.Controllers;

public class PostsController(
    ApplicationDbContext db,
    UserManager<ApplicationUser> users) : Controller
{
    public async Task<IActionResult> Details(int id)
    {
        var post = await db.Posts
            .Include(p => p.Author)
            .Include(p => p.Likes)
            .Include(p => p.Comments).ThenInclude(c => c.Author)
            .Include(p => p.PostTags).ThenInclude(pt => pt.Tag)
            .FirstOrDefaultAsync(p => p.Id == id && p.IsPublished);

        if (post == null) return NotFound();

        ViewBag.IsLiked = User.Identity?.IsAuthenticated == true &&
            post.Likes.Any(l => l.UserId == users.GetUserId(User));
        ViewBag.CommentModel = new CommentFormViewModel { PostId = id };
        return View(post);
    }

    [Authorize]
    public IActionResult Create() => View(new PostFormViewModel());

    [HttpPost, ValidateAntiForgeryToken, Authorize]
    public async Task<IActionResult> Create(PostFormViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var userId = users.GetUserId(User)!;
        var post = new Post
        {
            Title = model.Title.Trim(),
            Excerpt = model.Excerpt.Trim(),
            Content = model.Content,
            CoverImageUrl = model.CoverImageUrl,
            IsPublished = model.IsPublished,
            AuthorId = userId
        };

        await ApplyTags(post, model.Tags);
        db.Posts.Add(post);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = post.Id });
    }

    [Authorize]
    public async Task<IActionResult> Edit(int id)
    {
        var post = await db.Posts.Include(p => p.PostTags).ThenInclude(pt => pt.Tag)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (post == null) return NotFound();
        if (post.AuthorId != users.GetUserId(User)) return Forbid();

        return View(new PostFormViewModel
        {
            Id = post.Id,
            Title = post.Title,
            Excerpt = post.Excerpt,
            Content = post.Content,
            CoverImageUrl = post.CoverImageUrl,
            IsPublished = post.IsPublished,
            Tags = string.Join(", ", post.PostTags.Select(x => x.Tag!.Name))
        });
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize]
    public async Task<IActionResult> Edit(int id, PostFormViewModel model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);

        var post = await db.Posts.Include(p => p.PostTags)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (post == null) return NotFound();
        if (post.AuthorId != users.GetUserId(User)) return Forbid();

        post.Title = model.Title.Trim();
        post.Excerpt = model.Excerpt.Trim();
        post.Content = model.Content;
        post.CoverImageUrl = model.CoverImageUrl;
        post.IsPublished = model.IsPublished;
        post.UpdatedAt = DateTime.UtcNow;

        db.PostTags.RemoveRange(post.PostTags);
        post.PostTags.Clear();
        await ApplyTags(post, model.Tags);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var post = await db.Posts.FirstOrDefaultAsync(p => p.Id == id);
        if (post == null) return NotFound();
        if (post.AuthorId != users.GetUserId(User)) return Forbid();

        db.Posts.Remove(post);
        await db.SaveChangesAsync();
        return RedirectToAction("Index", "Home");
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize]
    public async Task<IActionResult> Like(int id)
    {
        var post = await db.Posts.Include(p => p.Likes)
            .FirstOrDefaultAsync(p => p.Id == id && p.IsPublished);
        if (post == null) return NotFound();

        var userId = users.GetUserId(User)!;
        var existing = post.Likes.FirstOrDefault(l => l.UserId == userId);

        if (existing != null)
        {
            db.PostLikes.Remove(existing);
        }
        else
        {
            db.PostLikes.Add(new PostLike { PostId = id, UserId = userId });
            if (post.AuthorId != userId)
            {
                db.Notifications.Add(new Notification
                {
                    RecipientId = post.AuthorId,
                    Message = $"{User.Identity!.Name} liked your post: {post.Title}",
                    Link = $"/Posts/Details/{id}"
                });
            }
        }

        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize]
    public async Task<IActionResult> Comment(CommentFormViewModel model)
    {
        if (!ModelState.IsValid) return RedirectToAction(nameof(Details), new { id = model.PostId });

        var post = await db.Posts.FirstOrDefaultAsync(p => p.Id == model.PostId && p.IsPublished);
        if (post == null) return NotFound();

        var userId = users.GetUserId(User)!;
        db.Comments.Add(new Comment
        {
            PostId = post.Id,
            AuthorId = userId,
            Body = model.Body.Trim()
        });

        if (post.AuthorId != userId)
        {
            db.Notifications.Add(new Notification
            {
                RecipientId = post.AuthorId,
                Message = $"{User.Identity!.Name} commented on your post: {post.Title}",
                Link = $"/Posts/Details/{post.Id}"
            });
        }

        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = post.Id });
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize]
    public async Task<IActionResult> DeleteComment(int id)
    {
        var comment = await db.Comments.FirstOrDefaultAsync(c => c.Id == id);
        if (comment == null) return NotFound();
        var userId = users.GetUserId(User);
        if (comment.AuthorId != userId && comment.Post?.AuthorId != userId)
        {
            var postOwner = await db.Posts.Where(p => p.Id == comment.PostId)
                .Select(p => p.AuthorId).FirstOrDefaultAsync();
            if (comment.AuthorId != userId && postOwner != userId) return Forbid();
        }

        var postId = comment.PostId;
        db.Comments.Remove(comment);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = postId });
    }

    private async Task ApplyTags(Post post, string? rawTags)
    {
        var names = (rawTags ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(t => t.Trim().TrimStart('#'))
            .Where(t => t.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(8);

        foreach (var name in names)
        {
            var tag = await db.Tags.FirstOrDefaultAsync(t => t.Name.ToLower() == name.ToLower());
            if (tag == null)
            {
                tag = new Tag { Name = name.Length > 40 ? name[..40] : name };
                db.Tags.Add(tag);
            }
            post.PostTags.Add(new PostTag { Post = post, Tag = tag });
        }
    }
}
