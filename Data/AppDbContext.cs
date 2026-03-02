using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<UrlMapping> UrlMappings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Индекс на ShortCode, поиск по нему происходит при каждом переходе,
        // без индекса при тысячах записей это станет узким местом
        modelBuilder.Entity<UrlMapping>()
            .HasIndex(u => u.ShortCode)
            .IsUnique();
    }
}