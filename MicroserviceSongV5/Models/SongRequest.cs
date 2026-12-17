using System.ComponentModel.DataAnnotations;

namespace MicroserviceSongV5.Models;

// Request body for POST /api/songs and PUT /api/songs/{id}.
// It intentionally omits IdSong: the database generates it on insert, and it comes from the URL on update.
// DataAnnotations are enforced automatically by the .NET 10 minimal API validation filter (AddValidation).
public sealed class SongRequest
{
    [Required(ErrorMessage = "SongName is required.")]
    [StringLength(50, ErrorMessage = "SongName cannot exceed 50 characters.")]
    public string SongName { get; set; } = string.Empty;

    [Required(ErrorMessage = "SongPath is required.")]
    [StringLength(255, ErrorMessage = "SongPath cannot exceed 255 characters.")]
    public string SongPath { get; set; } = string.Empty;

    // Nullable because PLAYS is NULLable in TBL_SONG.
    public int? Plays { get; set; }
}
