using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using MicroserviceSongV5.Data;
using MicroserviceSongV5.Models;

var builder = WebApplication.CreateBuilder(args);

// Read the SQL Server connection string from appsettings.json ("ConnectionStrings:SongDb").
// Failing fast here gives a clear error if the configuration entry is missing.
var connectionString = builder.Configuration.GetConnectionString("SongDb")
    ?? throw new InvalidOperationException("Connection string 'SongDb' is not configured.");

// Register SongDbContext with the dependency injection container.
// AddDbContext registers it as scoped (one instance per HTTP request) and configures
// EF Core to use SQL Server. EnableRetryOnFailure retries transient SQL errors.
builder.Services.AddDbContext<SongDbContext>(options =>
    options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure()));

// .NET 10 built-in validation: automatically validates DataAnnotations on request DTOs
// (SongRequest) before an endpoint handler runs, returning 400 ProblemDetails on failure.
builder.Services.AddValidation();

// Register the API explorer and Swagger generator used to build the OpenAPI document.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MicroserviceSongV5",
        Version = "v1",
        Description = "Minimal Web API for CRUD operations on the TBL_SONG table in SQL Server."
    });
});

var app = builder.Build();

// Expose Swagger UI while developing. The launch profiles set ASPNETCORE_ENVIRONMENT=Development,
// so the UI is available at http://localhost:5263/swagger.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "MicroserviceSongV5 v1");
        options.DocumentTitle = "MicroserviceSongV5 API";
    });
}
else
{
    // Outside local development, redirect plain HTTP requests to HTTPS.
    app.UseHttpsRedirection();
}

// Group every song endpoint under /api/songs. Grouping keeps routes and OpenAPI tags consistent.
var songs = app.MapGroup("/api/songs")
    .WithTags("Songs");

// READ ALL: GET /api/songs
// AsNoTracking is used for read-only queries because no entity changes are saved.
songs.MapGet("", async (SongDbContext db, CancellationToken cancellationToken) =>
        await db.Songs
            .AsNoTracking()
            .OrderBy(s => s.IdSong)
            .ToListAsync(cancellationToken))
    .WithName("GetSongs")
    .WithSummary("Get all songs")
    .Produces<List<Song>>(StatusCodes.Status200OK);

// READ ONE: GET /api/songs/{id}
// Returns 404 when no row with the supplied primary key exists.
songs.MapGet("/{id:int}", async (int id, SongDbContext db, CancellationToken cancellationToken) =>
{
    var song = await db.Songs
        .AsNoTracking()
        .FirstOrDefaultAsync(s => s.IdSong == id, cancellationToken);

    return song is null ? Results.NotFound() : Results.Ok(song);
})
    .WithName("GetSongById")
    .WithSummary("Get a song by its ID")
    .Produces<Song>(StatusCodes.Status200OK)
    .Produces(StatusCodes.Status404NotFound);

// CREATE: POST /api/songs
// SongRequest is validated automatically by the .NET 10 validation filter (see SongRequest).
songs.MapPost("", async (SongRequest input, SongDbContext db, CancellationToken cancellationToken) =>
{
    // Map the DTO to the entity. ID_SONG is omitted because SQL Server generates it (IDENTITY).
    var song = new Song
    {
        SongName = input.SongName.Trim(),
        SongPath = input.SongPath.Trim(),
        Plays = input.Plays
    };

    db.Songs.Add(song);
    await db.SaveChangesAsync(cancellationToken);

    // 201 Created + Location header pointing to GET /api/songs/{id}.
    return Results.CreatedAtRoute("GetSongById", new { id = song.IdSong }, song);
})
    .WithName("CreateSong")
    .WithSummary("Create a song")
    .Produces<Song>(StatusCodes.Status201Created)
    .ProducesValidationProblem();

// UPDATE: PUT /api/songs/{id}
// Replaces the editable columns of an existing row. The primary key is never changed.
songs.MapPut("/{id:int}", async (int id, SongRequest input, SongDbContext db, CancellationToken cancellationToken) =>
{
    // FindAsync returns a tracked entity so EF Core can detect and persist the changes below.
    var song = await db.Songs.FindAsync([id], cancellationToken);
    if (song is null)
    {
        return Results.NotFound();
    }

    song.SongName = input.SongName.Trim();
    song.SongPath = input.SongPath.Trim();
    song.Plays = input.Plays;

    await db.SaveChangesAsync(cancellationToken);
    return Results.Ok(song);
})
    .WithName("UpdateSong")
    .WithSummary("Update an existing song")
    .Produces<Song>(StatusCodes.Status200OK)
    .ProducesValidationProblem()
    .Produces(StatusCodes.Status404NotFound);

// DELETE: DELETE /api/songs/{id}
// Returns 204 No Content on success and 404 when the row does not exist.
songs.MapDelete("/{id:int}", async (int id, SongDbContext db, CancellationToken cancellationToken) =>
{
    var song = await db.Songs.FindAsync([id], cancellationToken);
    if (song is null)
    {
        return Results.NotFound();
    }

    db.Songs.Remove(song);
    await db.SaveChangesAsync(cancellationToken);
    return Results.NoContent();
})
    .WithName("DeleteSong")
    .WithSummary("Delete a song")
    .Produces(StatusCodes.Status204NoContent)
    .Produces(StatusCodes.Status404NotFound);

app.Run();
