using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using TP2.Models;
namespace TP2.Data;
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<MembershipType> MembershipTypes => Set<MembershipType>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<PanierParUser> Paniers => Set<PanierParUser>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Genre>().HasData(
            new Genre { Id = 1, GenreName = "Action" },
            new Genre { Id = 2, GenreName = "Comédie" },
            new Genre { Id = 3, GenreName = "Drame" }
        );

        modelBuilder.Entity<MembershipType>().HasData(
            new MembershipType { Id = 1, SignUpFee = 100, DurationInMonth = 12, DiscountRate = 40 },
            new MembershipType { Id = 2, SignUpFee = 50, DurationInMonth = 6, DiscountRate = 30 }
        );

        string movieJsonPath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "Movies.json");
        if (System.IO.File.Exists(movieJsonPath))
        {
            string movieJson = System.IO.File.ReadAllText(movieJsonPath);
            List<Movie>? movies = JsonSerializer.Deserialize<List<Movie>>(movieJson);
            if (movies != null)
            {
                foreach (var m in movies)
                {
                    modelBuilder.Entity<Movie>().HasData(m);
                }
            }
        }
        string customerJsonPath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "Customers.json");
        if (System.IO.File.Exists(customerJsonPath))
        {
            string customerJson = System.IO.File.ReadAllText(customerJsonPath);
            List<Customer>? customers = JsonSerializer.Deserialize<List<Customer>>(customerJson);
            if (customers != null)
            {
                foreach (var c in customers)
                {
                    modelBuilder.Entity<Customer>().HasData(c);
                }
            }
        }
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Laptop", Price = 1200 },
            new Product { Id = 2, Name = "Mouse", Price = 25 },
            new Product { Id = 3, Name = "Keyboard", Price = 45 }
        );
        modelBuilder.Entity<Movie>()
            .HasOne(m => m.Genre)
            .WithMany(g => g.Movies)
            .HasForeignKey(m => m.GenreId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Customer>()
            .HasOne(c => c.MembershipType)
            .WithMany(m => m.Customers)
            .HasForeignKey(c => c.MembershipTypeId)
            .OnDelete(DeleteBehavior.SetNull);
        modelBuilder.Entity<Customer>()
            .HasMany(c => c.Movies)
            .WithMany(m => m.Customers)
            .UsingEntity<Dictionary<string, object>>(
                "CustomerMovie",
                j => j.HasOne<Movie>().WithMany().HasForeignKey("MovieId"),
                j => j.HasOne<Customer>().WithMany().HasForeignKey("CustomerId"),
                j =>
                {
                    j.HasKey("CustomerId", "MovieId");
                });
        modelBuilder.Entity<Movie>()
            .Property(m => m.Name)
            .HasMaxLength(200)
            .IsRequired();
        modelBuilder.Entity<Genre>()
            .Property(g => g.GenreName)
            .HasMaxLength(100)
            .IsRequired();
        modelBuilder.Entity<Customer>()
            .Property(c => c.Name)
            .HasMaxLength(100)
            .IsRequired();
    }
}