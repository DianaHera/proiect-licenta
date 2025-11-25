using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PROIECT_Web.Models;
using System.Reflection.Emit;

namespace PROIECT_Web.Data;


public class PROIECT_WebContext : IdentityDbContext<IdentityUser>
{
    public PROIECT_WebContext(DbContextOptions<PROIECT_WebContext> options)
        : base(options)
    {
    }
    public DbSet<PROIECT_Web.Models.Reteta> Retete { get; set; }

    public DbSet<Lectie> Lectii { get; set; } = default!;

    public DbSet<Comentariu> Comentarii { get; set; } = default!;

    public DbSet<Favorite> Favorite { get; set; } = default!;
    public DbSet<Categorie> Categorii { get; set; }
    public DbSet<RetetaCategorie> ReteteCategorii { get; set; }
    public DbSet<Rating> Ratinguri { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        // Customize the ASP.NET Identity model and override the defaults if needed.
        // For example, you can rename the ASP.NET Identity table names and more.
        // Add your customizations after calling base.OnModelCreating(builder);
        builder.Entity<RetetaCategorie>()
            .HasKey(rc => new { rc.RetetaId, rc.CategorieId });

        builder.Entity<RetetaCategorie>()
            .HasOne(rc => rc.Reteta)
            .WithMany(r => r.ReteteCategorii)
            .HasForeignKey(rc => rc.RetetaId);

        builder.Entity<RetetaCategorie>()
            .HasOne(rc => rc.Categorie)
            .WithMany(c => c.ReteteCategorii)
            .HasForeignKey(rc => rc.CategorieId);
        builder.Entity<Categorie>().HasData(
    new Categorie { Id = 1, Nume = "Desert" },
    new Categorie { Id = 2, Nume = "Snack" },
    new Categorie { Id = 3, Nume = "Breakfast" },
    new Categorie { Id = 4, Nume = "Quick recipe" },
    new Categorie { Id = 5, Nume = "Bread" },
    new Categorie { Id = 6, Nume = "Lunch" }
);


    }
}
