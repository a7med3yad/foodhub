using Food_Hub.Core.Entities;
using System.Linq;

namespace Food_Hub.Core.Interfaces.Repositories
{
    public interface IOrderRepository : IRepository<Order>
    {
        IQueryable<Order> ReadOrders();
        IQueryable<Order> ReadOrdersInclude();
    }
}
