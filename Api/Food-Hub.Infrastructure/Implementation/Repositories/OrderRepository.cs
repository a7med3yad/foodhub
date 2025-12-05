using Food_Hub.Core.Entities;
using Food_Hub.Core.Interfaces.Repositories;
using Food_Hub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Food_Hub.Infrastructure.Implementation.Repositories
{
    public class OrderRepository : Repository<Order>, IOrderRepository
    {
        private readonly FoodHubDbContext _context;

        public OrderRepository(FoodHubDbContext context) : base(context)
        {
            _context = context;
        }

        public IQueryable<Order> ReadOrders()
        {
            return _context.Orders.AsNoTracking();
        }

        public IQueryable<Order> ReadOrdersInclude()
        {
            var query = _context.Orders
                .Include(o => o.ProductOrders)
                    .ThenInclude(po => po.ProductDetail)
                        .ThenInclude(pd => pd.Product)
                            .ThenInclude(p => p.Restaurant)
                .Include(o => o.Customer)
                    .ThenInclude(u => u.UserPhoto)
                .Include(o => o.Merchant)
                    .ThenInclude(u => u.UserPhoto)
                .Include(o => o.BillingAddress);

            return query.AsNoTracking();
        }
    }
}
