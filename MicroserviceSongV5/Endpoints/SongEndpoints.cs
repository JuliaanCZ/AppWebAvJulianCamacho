using MicroserviceSongV5.Models;
using MicroserviceSongV5.Repositories;

namespace MicroserviceSongV5.Endpoints;

// Agrupa las rutas del CRUD sin usar controladores MVC.
public static class SongEndpoints
{
    public static void MapSongEndpoints(this WebApplication app)
    {
        var songs = app.MapGroup("/api/songs").WithTags("Songs");

        songs.MapGet("", (ISongRepository repo) => repo.GetAllAsync());

        songs.MapGet("/{id:int}", async (int id, ISongRepository repo) =>
        {
            var song = await repo.GetAsync(id);
            return song is null ? Results.NotFound() : Results.Ok(song);
        }).Produces<Song>().Produces(404);

        songs.MapPost("", async (Song song, ISongRepository repo) =>
        {
            var saved = await repo.CreateAsync(song);
            return Results.Created($"/api/songs/{saved.IdSong}", saved);
        }).Produces<Song>(201);

        songs.MapPut("/{id:int}", async (int id, Song song, ISongRepository repo) =>
        {
            var saved = await repo.UpdateAsync(id, song);
            return saved is null ? Results.NotFound() : Results.Ok(saved);
        }).Produces<Song>().Produces(404);

        songs.MapDelete("/{id:int}", async (int id, ISongRepository repo) =>
            await repo.DeleteAsync(id) ? Results.NoContent() : Results.NotFound())
            .Produces(204).Produces(404);
    }
}
