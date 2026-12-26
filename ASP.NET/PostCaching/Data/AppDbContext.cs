using Microsoft.EntityFrameworkCore;
using PostCaching.Models;

namespace PostCaching.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Post> Posts => Set<Post>();
}
