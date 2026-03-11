using PrimeVideo.Infrastructure.Configurations;
using PrimeVideo.Core;
using Microsoft.EntityFrameworkCore;

namespace PrimeVideo.Infrastructure
{
    public class AppDbContext : DbContext
    {
        private const string ConnectionString = 
        "";

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(ConnectionString);
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new MovieConfiguration());
            modelBuilder.ApplyConfiguration(new UserConfiguration());
            base.OnModelCreating(modelBuilder);
        }

        public DbSet<Movie> Movies { get; set; }
        public DbSet<User> Users { get; set; }
    }
}