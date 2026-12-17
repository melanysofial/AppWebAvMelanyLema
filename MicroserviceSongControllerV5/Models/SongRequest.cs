using System.ComponentModel.DataAnnotations;

namespace MicroserviceSongControllerV5.Models;

// Input DTO for POST and PUT requests.
// It deliberately omits IdSong so clients cannot choose or overwrite the IDENTITY primary key.
// [ApiController] validates these DataAnnotations automatically and returns 400 ProblemDetails on failure.
public class SongRequest
{
    [Required(ErrorMessage = "SongName is required.")]
    [StringLength(50, ErrorMessage = "SongName cannot exceed 50 characters.")]
    public string SongName { get; set; } = string.Empty;

    [Required(ErrorMessage = "SongPath is required.")]
    [StringLength(255, ErrorMessage = "SongPath cannot exceed 255 characters.")]
    public string SongPath { get; set; } = string.Empty;

    // Nullable because PLAYS is NULLable in SQL Server; when supplied it must be zero or greater.
    [Range(0, int.MaxValue, ErrorMessage = "Plays cannot be negative.")]
    public int? Plays { get; set; }
}
