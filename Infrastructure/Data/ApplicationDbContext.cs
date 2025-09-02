using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
       
        
            public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
            {

            }

            public DbSet<User> Users { get; set; }
            public DbSet<Recipe> Recipes { get; set; }
            public DbSet<Category> Categories { get; set; }
            public DbSet<RecipeCategory> RecipeCategories { get; set; }
            public DbSet<Favorite> Favorites { get; set; }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);

                // Composite key for RecipeCategory
                modelBuilder.Entity<RecipeCategory>()
                    .HasKey(rc => new { rc.RecipeId, rc.CategoryId });

                modelBuilder.Entity<RecipeCategory>()
                    .HasOne(rc => rc.Recipe)
                    .WithMany(r => r.RecipeCategories)
                    .HasForeignKey(rc => rc.RecipeId);

                modelBuilder.Entity<RecipeCategory>()
                    .HasOne(rc => rc.Category)
                    .WithMany(c => c.RecipeCategories)
                    .HasForeignKey(rc => rc.CategoryId);

                // Composite key for Favorite
                modelBuilder.Entity<Favorite>()
                    .HasKey(f => new { f.UserId, f.RecipeId });

                modelBuilder.Entity<Favorite>()
                    .HasOne(f => f.User)
                    .WithMany(u => u.Favorites)
                    .HasForeignKey(f => f.UserId);

                modelBuilder.Entity<Favorite>()
                    .HasOne(f => f.Recipe)
                    .WithMany(r => r.Favorites)
                    .HasForeignKey(f => f.RecipeId);


                  modelBuilder.Entity<Favorite>()
                  .HasOne(f => f.User)
                  .WithMany(u => u.Favorites)
                  .HasForeignKey(f => f.UserId)
                  .OnDelete(DeleteBehavior.Restrict); // or .NoAction()

    

            // Audit trail: CreatedBy and UpdatedBy relationships


            // Global query filter for soft delete (optional)

        }
        }
}
