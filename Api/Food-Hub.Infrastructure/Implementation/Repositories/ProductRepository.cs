using Food_Hub.Core.Entities;
using Food_Hub.Core.Interfaces.Repositories;
using Food_Hub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Food_Hub.Infrastructure.Implementation.Repositories
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        private readonly FoodHubDbContext _context;

        public ProductRepository(FoodHubDbContext context) : base(context)
        {
            _context = context;
        }

        public IQueryable<Product> ReadProducts()
        {
            return _context.Products.AsNoTracking();
        }

        public IQueryable<Product> ReadProductsInclude()
        {
            var query = _context.Products
                .Include(p => p.ProductDetails)
                    .ThenInclude(pd => pd.ProductDetailAttributes)
                        .ThenInclude(a => a.Attribute)
                .Include(p => p.ProductDetails)
                    .ThenInclude(pd => pd.ProductDetailAttributes)
                        .ThenInclude(a => a.MeasureUnit)
                .Include(p => p.ProductCategories)
                    .ThenInclude(pc => pc.Category)
                .Include(p => p.ProductPhotos)
                .Include(p => p.Restaurant);

            return query.AsNoTracking();
        }

        public IQueryable<Product> ReadProductsIncludeTracking()
        {
            var query = _context.Products
                .Include(p => p.ProductDetails)
                    .ThenInclude(pd => pd.ProductDetailAttributes)
                        .ThenInclude(a => a.Attribute)
                .Include(p => p.ProductDetails)
                    .ThenInclude(pd => pd.ProductDetailAttributes)
                        .ThenInclude(a => a.MeasureUnit)
                .Include(p => p.ProductCategories)
                    .ThenInclude(pc => pc.Category)
                .Include(p => p.ProductPhotos)
                .Include(p => p.Restaurant);

            return query;
        }
    }
}
