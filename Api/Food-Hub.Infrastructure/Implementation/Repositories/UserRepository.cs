using Food_Hub.Core.Entities;
using Food_Hub.Core.Interfaces.Repositories;
using Food_Hub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Food_Hub.Infrastructure.Implementation.Repositories
{
    public class UserRepository : Repository<ApplicationUser>, IUserRepository
    {
        private readonly FoodHubDbContext _context;

        public UserRepository(FoodHubDbContext context) : base(context)
        {
            _context = context;
        }

        public IQueryable<ApplicationUser> ReadCustomer()
        {
            var query = _context.Users
                .Include(e => e.Customer)
                .Include(e => e.Addresses)
                .Include(e => e.UserPhoto);

            return query.AsNoTracking();
        }

        public IQueryable<ApplicationUser> ReadMerchants()
        {
            var query = _context.Users
                .Include(e => e.Restaurant)
                    .ThenInclude(r => r.RestaurantCategories)
                        .ThenInclude(rc => rc.CategoryOfRestaurant)
                .Include(e => e.Addresses)
                .Include(e => e.UserPhoto);

            return query.AsNoTracking();
        }
    }
}
