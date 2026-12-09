using System.ComponentModel.DataAnnotations;

namespace BlogSpace.Models;

public class Post
{
    public int Id { get; set; }

    [Required, StringLength(160)]
    public string Title { get; set; } = "";

    [Required, StringLength(300)]
    public string Excerpt { get; set; } = "";

    [Required]
    public string Content { get; set; } = "";

    [StringLength(500)]
    public string? CoverImageUrl { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsPublished { get; set; } = true;

    [Required]
    public string AuthorId { get; set; } = "";
    public ApplicationUser? Author { get; set; }

    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<PostLike> Likes { get; set; } = new List<PostLike>();
    public ICollection<PostTag> PostTags { get; set; } = new List<PostTag>();
}
