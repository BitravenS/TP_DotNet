using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SecureCore.Models;
namespace SecureCore.Data;
public class ApplicationDbContext : IdentityDbContext<CoreUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
    public DbSet<Produit> Produits { get; set; }
    public DbSet<PanierParUser> PanierParUsers { get; set; }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<PanierParUser>()
            .HasOne(p => p.User)
            .WithMany()
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Entity<PanierParUser>()
            .HasOne(p => p.Produit)
            .WithMany()
            .HasForeignKey(p => p.ProduitId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
