using Microsoft.EntityFrameworkCore;
using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.Data;

// EF Core DbContext: represents a session with the BDD_PoliMusic_Song database.
// Registered in Program.cs with AddDbContext (scoped) and injected into SongService.
public class SongDbContext(DbContextOptions<SongDbContext> options) : DbContext(options)
{
    // DbSet maps to TBL_SONG and is the entry point for LINQ queries and SaveChanges.
    public DbSet<Song> Songs => Set<Song>();

    // Fluent API configuration is the single source of truth for the entity-to-table mapping.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Song>(entity =>
        {
            entity.ToTable("TBL_SONG");
            entity.HasKey(e => e.IdSong).HasName("PK_TBL_SONG");

            // IDENTITY(1,1): SQL Server generates the value on INSERT.
            entity.Property(e => e.IdSong)
                  .HasColumnName("ID_SONG")
                  .ValueGeneratedOnAdd();

            // varchar(50) NOT NULL -> IsUnicode(false) keeps the column as varchar (not nvarchar).
            entity.Property(e => e.SongName)
                  .HasColumnName("SONG_NAME")
                  .HasMaxLength(50)
                  .IsUnicode(false)
                  .IsRequired();

            // varchar(255) NOT NULL
            entity.Property(e => e.SongPath)
                  .HasColumnName("SONG_PATH")
                  .HasMaxLength(255)
                  .IsUnicode(false)
                  .IsRequired();

            // int NULL
            entity.Property(e => e.Plays)
                  .HasColumnName("PLAYS");
        });
    }
}
