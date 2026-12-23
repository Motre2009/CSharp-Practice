using FootballLeague.Models;
using Microsoft.EntityFrameworkCore;

namespace FootballLeague.Data;

public class LeagueContext : DbContext
{
    public DbSet<Team> Teams { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=C:\\Project SQL\\Model\\model.db");
    }
}