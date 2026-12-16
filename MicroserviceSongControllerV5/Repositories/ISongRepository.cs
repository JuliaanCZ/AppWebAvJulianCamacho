using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.Repositories;

public interface ISongRepository
{
    Task<List<Song>> GetAllAsync();
    Task<Song?> GetAsync(int id);
    Task<Song> CreateAsync(Song song);
    Task<Song?> UpdateAsync(int id, Song song);
    Task<bool> DeleteAsync(int id);
}
