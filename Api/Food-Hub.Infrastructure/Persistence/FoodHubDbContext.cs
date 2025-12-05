using Food_Hub.Core.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Food_Hub.Infrastructure.Persistence
{
    public class FoodHubDbContext : IdentityDbContext<ApplicationUser>
    {
        public FoodHubDbContext()
        {
        }

        public FoodHubDbContext(DbContextOptions<FoodHubDbContext> options)
            : base(options)
        {
        }

        // DbSet properties for all entities
        // Note: Users property is inherited from IdentityDbContext<ApplicationUser>
        public DbSet<Restaurant> Restaurants { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductDetail> ProductDetails { get; set; }
        public DbSet<ProductOrder> ProductOrders { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<CategoryOfProduct> CategoryOfProducts { get; set; }
        public DbSet<ProductCategory> ProductCategories { get; set; }
        public DbSet<CategoryOfRestaurant> CategoryOfRestaurants { get; set; }
        public DbSet<RestaurantCategory> RestaurantCategories { get; set; }
        public DbSet<Food_Hub.Core.Entities.Attribute> Attributes { get; set; }
        public DbSet<ProductDetailAttribute> ProductDetailAttributes { get; set; }
        public DbSet<MeasureUnit> MeasureUnits { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<UserPhoto> UserPhotos { get; set; }
        public DbSet<ProductPhoto> ProductPhotos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Apply all entity configurations from assembly
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}

