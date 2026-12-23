using Microsoft.EntityFrameworkCore;
namespace GamesProject.Models;
public class GameDbContext : DbContext
{
    public DbSet<Country> Countries { get; set; }
    public DbSet<City> Cities { get; set; }
    public DbSet<Studio> Studios { get; set; }
    public DbSet<Game> Games { get; set; }
    public DbSet<Genre> Genres { get; set; }

    public GameDbContext() { }

    public GameDbContext(DbContextOptions<GameDbContext> options) : base(options) { }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlite("Data Source=C:\\Project SQL\\Games\\games.db");
    }
}
