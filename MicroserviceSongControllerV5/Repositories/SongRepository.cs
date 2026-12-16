using Microsoft.EntityFrameworkCore;
using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.Repositories;

public class SongRepository(SongContext db) : ISongRepository
{
    // Las consultas de lectura no necesitan seguimiento de cambios.
    public Task<List<Song>> GetAllAsync() =>
        db.Songs.AsNoTracking().OrderBy(s => s.IdSong).ToListAsync();

    public Task<Song?> GetAsync(int id) =>
        db.Songs.AsNoTracking().FirstOrDefaultAsync(s => s.IdSong == id);

    public async Task<Song> CreateAsync(Song song)
    {
        song.IdSong = 0; // SQL Server genera el identificador.
        db.Songs.Add(song);
        await db.SaveChangesAsync();
        return song;
    }

    public async Task<Song?> UpdateAsync(int id, Song song)
    {
        var current = await db.Songs.FindAsync(id);
        if (current is null) return null;

        current.SongName = song.SongName;
        current.SongPath = song.SongPath;
        current.Plays = song.Plays;
        await db.SaveChangesAsync();
        return current;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var current = await db.Songs.FindAsync(id);
        if (current is null) return false;

        db.Songs.Remove(current);
        await db.SaveChangesAsync();
        return true;
    }
}
