using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace BlogSpace.Models;

public class ApplicationUser : IdentityUser
{
    [StringLength(80)]
    public string? DisplayName { get; set; }

    [StringLength(300)]
    public string? Bio { get; set; }

    public ICollection<Post> Posts { get; set; } = new List<Post>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
