using System.ComponentModel.DataAnnotations;

namespace LeagueManager.Models;

public class Course
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string Location { get; set; } = string.Empty;

    [Range(54, 80)]
    public int Par { get; set; }

    [Required, StringLength(80)]
    public string Designer { get; set; } = string.Empty;

    [Required, StringLength(120)]
    [Display(Name = "Known For")]
    public string KnownFor { get; set; } = string.Empty;
}
