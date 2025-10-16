using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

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

        public DbSet<Notification> Notifications { get; set; }

        public DbSet<Cart> carts { get; set; }

        public DbSet<CartItem> cartItems { get; set; }


        public DbSet<Delivery> Deliveries { get; set; }

        public DbSet<DeliveryDriver> DeliveryDrivers { get; set; }
        public DbSet<Restaurant> Restaurants { get; set; } // Add this line to define the Restaurant entity>

        public DbSet<Review> Reviews { get; set; }
        public DbSet<Menu> Menus { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<RoleFeature> RoleFeatures { get; set; }

        public DbSet<Role> Roles { get; set; }
        public DbSet<Feature> Features { get; set; }

        public DbSet<Branch> Branches { get; set; } // Add this line to define the Branch entity>

        public DbSet<BranchStaff> BranchesStaff { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());



        }
    }
}
