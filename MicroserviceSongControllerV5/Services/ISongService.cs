using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.Services;

// Business/data-access contract for songs.
// The controller depends on this abstraction instead of SongDbContext, which keeps the
// controller thin and makes the data layer easy to replace or mock in unit tests.
public interface ISongService
{
    // Returns every song ordered by ID (read-only query).
    Task<IReadOnlyList<Song>> GetAllAsync(CancellationToken cancellationToken = default);

    // Returns the song with the given ID, or null when it does not exist.
    Task<Song?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    // Inserts a new song and returns it with the SQL Server-generated ID.
    Task<Song> CreateAsync(SongRequest request, CancellationToken cancellationToken = default);

    // Updates an existing song; returns null when the ID does not exist.
    Task<Song?> UpdateAsync(int id, SongRequest request, CancellationToken cancellationToken = default);

    // Deletes a song; returns false when the ID does not exist.
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
