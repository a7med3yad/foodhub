using Food_Hub.Core.Entities;
using System.Linq;

namespace Food_Hub.Core.Interfaces.Repositories
{
    public interface IProductRepository : IRepository<Product>
    {
        IQueryable<Product> ReadProducts();
        IQueryable<Product> ReadProductsInclude();
        IQueryable<Product> ReadProductsIncludeTracking();
    }
}
