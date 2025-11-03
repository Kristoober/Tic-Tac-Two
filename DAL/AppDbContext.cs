using Domain;
using Microsoft.EntityFrameworkCore;

namespace DAL;

public class AppDbContext : DbContext
{
    public DbSet<ConfigEntity> Configurations { get; set; }
    public DbSet<GameStateEntity> SaveGames { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ConfigEntity>().ToTable("Configurations");
        modelBuilder.Entity<GameStateEntity>().ToTable("GameStates");
    }
}