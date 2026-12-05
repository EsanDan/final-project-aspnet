using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace LeagueManager.Models;

public class Player
{
    public int Id { get; set; }

    [Required, StringLength(60)]
    [Display(Name = "First Name")]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(60)]
    [Display(Name = "Last Name")]
    public string LastName { get; set; } = string.Empty;

    // Golf handicap index (lower is better). 54.0 is the maximum under the World Handicap System.
    [Range(0, 54)]
    [Precision(4, 1)]
    [Display(Name = "Handicap")]
    public decimal Handicap { get; set; }

    [Display(Name = "Team")]
    [Range(1, int.MaxValue, ErrorMessage = "Please choose a team.")]
    public int TeamId { get; set; }

    public Team? Team { get; set; }

    public string FullName => $"{FirstName} {LastName}";
}
