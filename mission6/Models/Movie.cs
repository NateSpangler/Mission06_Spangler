using System.ComponentModel.DataAnnotations;
namespace mission6.Models;

public class Movie
{
    public int MovieId { get; set; }

    [Required]
    public string Category { get; set; } = string.Empty;

    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Year { get; set; } = string.Empty;

    [Required]
    public string Director { get; set; } = string.Empty;

    [Required]
    public string Rating { get; set; } = string.Empty;

    public bool Edited { get; set; }

    public string? LentTo { get; set; }

    [StringLength(25, ErrorMessage = "Notes must be 25 characters or less.")]
    public string? Notes { get; set; }
}