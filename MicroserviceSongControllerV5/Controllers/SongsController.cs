using Microsoft.AspNetCore.Mvc;
using MicroserviceSongControllerV5.Models;
using MicroserviceSongControllerV5.Repositories;

namespace MicroserviceSongControllerV5.Controllers;

[ApiController]
[Route("api/songs")]
public class SongsController(ISongRepository repo) : ControllerBase
{
    [HttpGet]
    public Task<List<Song>> GetAll() => repo.GetAllAsync();

    [HttpGet("{id:int}")]
    [ProducesResponseType<Song>(200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<Song>> Get(int id)
    {
        var song = await repo.GetAsync(id);
        return song is null ? NotFound() : Ok(song);
    }

    [HttpPost]
    [ProducesResponseType<Song>(201)]
    public async Task<ActionResult<Song>> Create(Song song)
    {
        var saved = await repo.CreateAsync(song);
        // Location apunta al recurso recién creado.
        return CreatedAtAction(nameof(Get), new { id = saved.IdSong }, saved);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType<Song>(200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<Song>> Update(int id, Song song)
    {
        var saved = await repo.UpdateAsync(id, song);
        return saved is null ? NotFound() : Ok(saved);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(int id) =>
        await repo.DeleteAsync(id) ? NoContent() : NotFound();
}
