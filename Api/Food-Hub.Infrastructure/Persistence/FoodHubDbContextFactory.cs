using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Food_Hub.Infrastructure.Persistence
{
    /// <summary>
    /// Design-time factory for creating FoodHubDbContext instances during EF Core migrations.
    /// This allows migrations to work WITHOUT requiring a live MySQL server connection.
    /// </summary>
    public class FoodHubDbContextFactory : IDesignTimeDbContextFactory<FoodHubDbContext>
    {
        public FoodHubDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<FoodHubDbContext>();

            // Use a stable MySqlServerVersion for design-time (no AutoDetect which requires DB connection)
            // This connection string is ONLY used during design-time for migrations
            // Runtime uses appsettings.json connection string
            var designTimeConnectionString = "Server=localhost;Port=3306;Database=FoodHubDB;Uid=root;Pwd=00000000;";

            optionsBuilder.UseMySql(
                designTimeConnectionString,
                new MySqlServerVersion(new Version(8, 0, 39)), // Stable version, no AutoDetect
                mySqlOptions =>
                {
                    mySqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(30),
                        errorNumbersToAdd: null);
                });

            // DO NOT call Database.EnsureCreated() or Database.Migrate() here
            // This factory is only for design-time tooling

            return new FoodHubDbContext(optionsBuilder.Options);
        }
    }
}
