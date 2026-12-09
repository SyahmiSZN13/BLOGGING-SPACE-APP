using System.ComponentModel.DataAnnotations;

namespace BlogSpace.Models;

public class Comment
{
    public int Id { get; set; }
    [Required, StringLength(1000)]
    public string Body { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int PostId { get; set; }
    public Post? Post { get; set; }
    [Required]
    public string AuthorId { get; set; } = "";
    public ApplicationUser? Author { get; set; }
}
