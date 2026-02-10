using Microsoft.EntityFrameworkCore;
using CineManager.Data.Interceptors;
using CineManager.Models;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Linq;
namespace CineManager.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Film> Films { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<MembershipType> MembershipTypes { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.AddInterceptors(new AuditLogInterceptor());
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Film>()
                .HasOne(m => m.Genre)
                .WithMany(g => g.Films)
                .HasForeignKey(m => m.GenreId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Client>()
                .HasOne(c => c.MembershipType)
                .WithMany(m => m.Clients)
                .HasForeignKey(c => c.MembershipTypeId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Genre>().HasData(
                new Genre { Id = 1, Name = "Action", Description = "Films d'action et d'aventure" },
                new Genre { Id = 2, Name = "Comédie", Description = "Films comiques et humoristiques" },
                new Genre { Id = 3, Name = "Drame", Description = "Films dramatiques et émotionnels" },
                new Genre { Id = 4, Name = "Science-Fiction", Description = "Films de science-fiction" },
                new Genre { Id = 5, Name = "Horreur", Description = "Films d'horreur et thriller" },
                new Genre { Id = 6, Name = "Romance", Description = "Films romantiques" },
                new Genre { Id = 7, Name = "Animation", Description = "Films d'animation" },
                new Genre { Id = 8, Name = "Documentaire", Description = "Documentaires" }
            );
            modelBuilder.Entity<MembershipType>().HasData(
                new MembershipType { Id = 1, Name = "Bronze", DiscountRate = 5, Description = "Adhésion Bronze" },
                new MembershipType { Id = 2, Name = "Silver", DiscountRate = 10, Description = "Adhésion Silver" },
                new MembershipType { Id = 3, Name = "Gold", DiscountRate = 15, Description = "Adhésion Gold" },
                new MembershipType { Id = 4, Name = "Platinum", DiscountRate = 20, Description = "Adhésion Platinum" }
            );
            SeedFilmsFromJson(modelBuilder);
        }
        private void SeedFilmsFromJson(ModelBuilder modelBuilder)
        {
            try
            {
                var jsonPath = Path.Combine(System.AppContext.BaseDirectory, "Data/JsonSeed/Films.json");
                if (File.Exists(jsonPath))
                {
                    var json = File.ReadAllText(jsonPath);
                    var movies = JsonSerializer.Deserialize<List<Film>>(json, new JsonSerializerOptions
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    });
                    if (movies != null && movies.Any())
                    {
                        modelBuilder.Entity<Film>().HasData(movies);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error seeding movies from JSON: {ex.Message}");
            }
        }
    }
}
