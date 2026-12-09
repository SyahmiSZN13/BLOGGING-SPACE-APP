using System.ComponentModel.DataAnnotations;

namespace BlogSpace.ViewModels;

public class PostFormViewModel
{
    public int? Id { get; set; }

    [Required, StringLength(160)]
    public string Title { get; set; } = "";

    [Required, StringLength(300)]
    public string Excerpt { get; set; } = "";

    [Required, MinLength(30)]
    public string Content { get; set; } = "";

    [Display(Name = "Cover image URL")]
    [StringLength(500)]
    public string? CoverImageUrl { get; set; }

    [Display(Name = "Tags (separate with commas)")]
    public string? Tags { get; set; }

    public bool IsPublished { get; set; } = true;
}
