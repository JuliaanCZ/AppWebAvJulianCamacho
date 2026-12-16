using Microsoft.EntityFrameworkCore;
using MicroserviceSongV5.Models;

namespace MicroserviceSongV5.Data;

public class SongContext(DbContextOptions<SongContext> options)
    : DbContext(options)
{
    public DbSet<Song> Songs => Set<Song>();
}
