using Microsoft.EntityFrameworkCore;
using dotnetWebApp.Models;

namespace dotnetWebApp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<Word> Words { get; set; } = null!;
}