using System.ComponentModel.DataAnnotations;

namespace BlogSpace.ViewModels;

public class CommentFormViewModel
{
    public int PostId { get; set; }
    [Required, StringLength(1000)]
    public string Body { get; set; } = "";
}
