using Microsoft.AspNetCore.Mvc;
using MicroserviceSongControllerV5.Models;
using MicroserviceSongControllerV5.Services;

namespace MicroserviceSongControllerV5.Controllers;

// Controller-based REST endpoints for TBL_SONG.
// [ApiController] enables automatic model validation (400 responses) and parameter binding.
// [Route("api/songs")] exposes this controller at /api/songs (lowercase keeps Swagger and URLs consistent).
[ApiController]
[Route("api/songs")]
[Produces("application/json")]
public class SongsController : ControllerBase
{
    private readonly ISongService _songService;

    // Constructor injection: the DI container supplies the scoped ISongService implementation
    // registered with AddScoped<ISongService, SongService>() in Program.cs.
    public SongsController(ISongService songService)
    {
        _songService = songService;
    }

    // GET /api/songs
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<Song>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<Song>>> GetAll(CancellationToken cancellationToken)
    {
        var songs = await _songService.GetAllAsync(cancellationToken);
        return Ok(songs);
    }

    // GET /api/songs/{id}
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Song), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Song>> GetById(int id, CancellationToken cancellationToken)
    {
        var song = await _songService.GetByIdAsync(id, cancellationToken);

        // 404 keeps "not found" distinct from a successful lookup.
        return song is null ? NotFound() : Ok(song);
    }

    // POST /api/songs
    [HttpPost]
    [ProducesResponseType(typeof(Song), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Song>> Create([FromBody] SongRequest request, CancellationToken cancellationToken)
    {
        var created = await _songService.CreateAsync(request, cancellationToken);

        // 201 Created plus a Location header pointing to GET /api/songs/{id}.
        return CreatedAtAction(nameof(GetById), new { id = created.IdSong }, created);
    }

    // PUT /api/songs/{id}
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(Song), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Song>> Update(int id, [FromBody] SongRequest request, CancellationToken cancellationToken)
    {
        var updated = await _songService.UpdateAsync(id, request, cancellationToken);

        return updated is null ? NotFound() : Ok(updated);
    }

    // DELETE /api/songs/{id}
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _songService.DeleteAsync(id, cancellationToken);

        // 204 No Content is the conventional success response for DELETE.
        return deleted ? NoContent() : NotFound();
    }
}
