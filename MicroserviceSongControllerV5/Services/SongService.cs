using Microsoft.EntityFrameworkCore;
using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.Services;

// Default implementation of ISongService, registered in Program.cs as:
// builder.Services.AddScoped<ISongService, SongService>();
// Scoped means one instance per HTTP request, matching the lifetime of the injected DbContext.
public class SongService : ISongService
{
    private readonly SongDbContext _db;

    // The DbContext is provided by the DI container through constructor injection.
    public SongService(SongDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<Song>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        // AsNoTracking avoids change-tracking overhead because these entities are only read.
        return await _db.Songs
            .AsNoTracking()
            .OrderBy(song => song.IdSong)
            .ToListAsync(cancellationToken);
    }

    public async Task<Song?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        // FirstOrDefaultAsync translates to SELECT ... WHERE ID_SONG = @id.
        return await _db.Songs
            .AsNoTracking()
            .FirstOrDefaultAsync(song => song.IdSong == id, cancellationToken);
    }

    public async Task<Song> CreateAsync(SongRequest request, CancellationToken cancellationToken = default)
    {
        // Map the DTO to the entity. IdSong is left at 0 so EF Core lets SQL Server
        // generate it via IDENTITY(1,1). Trim removes accidental surrounding whitespace.
        var song = new Song
        {
            SongName = request.SongName.Trim(),
            SongPath = request.SongPath.Trim(),
            Plays = request.Plays
        };

        _db.Songs.Add(song);
        await _db.SaveChangesAsync(cancellationToken);

        // After SaveChanges, EF Core copies the generated ID_SONG back into song.IdSong.
        return song;
    }

    public async Task<Song?> UpdateAsync(int id, SongRequest request, CancellationToken cancellationToken = default)
    {
        // FindAsync returns a tracked entity (or null), so EF Core can detect the changes below.
        var song = await _db.Songs.FindAsync([id], cancellationToken);
        if (song is null)
        {
            return null;
        }

        // Only the editable columns are copied; the primary key is never modified.
        song.SongName = request.SongName.Trim();
        song.SongPath = request.SongPath.Trim();
        song.Plays = request.Plays;

        await _db.SaveChangesAsync(cancellationToken);
        return song;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var song = await _db.Songs.FindAsync([id], cancellationToken);
        if (song is null)
        {
            return false;
        }

        _db.Songs.Remove(song);
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
