using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using FoodWorld.Models;
using System.Reflection.Emit;


namespace FoodWorld.Data
{
    public class FoodWorldContext : IdentityDbContext<ApplicationUser>
    {
        public FoodWorldContext(DbContextOptions<FoodWorldContext> options)
            : base(options)
        {
        }

        public DbSet<Reteta> Retete { get; set; } = default!;
        public DbSet<Lectie> Lectii { get; set; } = default!;
        public DbSet<Comentariu> Comentarii { get; set; } = default!;
        public DbSet<Favorite> Favorite { get; set; } = default!;
        public DbSet<Categorie> Categorii { get; set; } = default!;
        public DbSet<RetetaCategorie> ReteteCategorii { get; set; } = default!;
        public DbSet<Rating> Ratinguri { get; set; } = default!;
        public DbSet<Follow> Follows { get; set; } = default!;
        public DbSet<ShoppingItem> ShoppingItems { get; set; }
        public DbSet<Conversation> Conversations { get; set; }
        public DbSet<UserMessage> UserMessages { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // many-to-many Reteta - Categorie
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

            // seed categorii
            builder.Entity<Categorie>().HasData(
                new Categorie { Id = 1, Nume = "Desert" },
                new Categorie { Id = 2, Nume = "Snack" },
                new Categorie { Id = 3, Nume = "Breakfast" },
                new Categorie { Id = 4, Nume = "Quick recipe" },
                new Categorie { Id = 5, Nume = "Bread" },
                new Categorie { Id = 6, Nume = "Lunch" }
            );

            builder.Entity<Follow>()
                .HasKey(f => new { f.FollowerId, f.FolloweeId });

            builder.Entity<Follow>()
                .HasOne(f => f.Follower)
                .WithMany(u => u.Following)
                .HasForeignKey(f => f.FollowerId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<Follow>()
                .HasOne(f => f.Followee)
                .WithMany(u => u.Followers)
                .HasForeignKey(f => f.FolloweeId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<UserMessage>()
                .HasOne(m => m.ReplyToMessage)
                .WithMany()
                .HasForeignKey(m => m.ReplyToMessageId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
