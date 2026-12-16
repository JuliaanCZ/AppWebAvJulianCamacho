using Microsoft.EntityFrameworkCore;
using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.Data;

public class SongContext(DbContextOptions<SongContext> options)
    : DbContext(options)
{
    public DbSet<Song> Songs => Set<Song>();
}
