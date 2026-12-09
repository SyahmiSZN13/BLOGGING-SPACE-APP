using System.ComponentModel.DataAnnotations;

namespace BlogSpace.Models;

public class Notification
{
    public int Id { get; set; }
    [Required, StringLength(240)]
    public string Message { get; set; } = "";
    public string? Link { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsRead { get; set; }
    [Required]
    public string RecipientId { get; set; } = "";
    public ApplicationUser? Recipient { get; set; }
}
