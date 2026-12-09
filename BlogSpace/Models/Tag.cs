using System.ComponentModel.DataAnnotations;

namespace BlogSpace.Models;

public class Tag
{
    public int Id { get; set; }
    [Required, StringLength(40)]
    public string Name { get; set; } = "";
    public ICollection<PostTag> PostTags { get; set; } = new List<PostTag>();
}
