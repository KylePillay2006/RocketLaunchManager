using Microsoft.EntityFrameworkCore;
using RocketLaunchManager.Models;

namespace RocketLaunchManager.Data
{
    public class RocketLaunchDbContext : DbContext
    {
        public RocketLaunchDbContext(DbContextOptions<RocketLaunchDbContext> options) : base(options) { }

        public DbSet<Rocket> Rockets { get; set; } = null!;
        public DbSet<Launchpad> Launchpads { get; set; } = null!;
        public DbSet<Launch> Launches { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure relationships
            modelBuilder.Entity<Launch>()
                .HasOne(l => l.Rocket)
                .WithMany(r => r.Launches)
                .HasForeignKey(l => l.RocketId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Launch>()
                .HasOne(l => l.Launchpad)
                .WithMany(p => p.Launches)
                .HasForeignKey(l => l.LaunchpadId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}