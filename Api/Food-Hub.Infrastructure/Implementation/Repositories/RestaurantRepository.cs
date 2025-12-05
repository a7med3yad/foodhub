using Food_Hub.Core.Entities;
using Food_Hub.Core.Interfaces.Repositories;
using Food_Hub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Food_Hub.Infrastructure.Implementation.Repositories
{
    public class RestaurantRepository : Repository<Restaurant>, IRestaurantRepository
    {
        private readonly FoodHubDbContext _context;

        public RestaurantRepository(FoodHubDbContext context) : base(context)
        {
            _context = context;
        }

        public IQueryable<Restaurant> ReadRestaurants()
        {
            return _context.Restaurants.AsNoTracking();
        }

        public IQueryable<Restaurant> ReadRestaurantsInclude()
        {
            var query = _context.Restaurants
                .Include(e => e.RestaurantCategories)
                    .ThenInclude(c => c.CategoryOfRestaurant)
                .Include(e => e.User)
                    .ThenInclude(u => u.UserPhoto);

            return query.AsNoTracking();
        }
    }
}
