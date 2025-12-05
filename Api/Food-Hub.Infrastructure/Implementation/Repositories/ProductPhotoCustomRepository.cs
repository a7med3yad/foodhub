using Food_Hub.Core.Entities;
using Food_Hub.Core.Interfaces.Repositories;
using Food_Hub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Food_Hub.Infrastructure.Implementation.Repositories
{
    public class ProductPhotoCustomRepository : Repository<ProductPhoto>, IProductPhotoCustomRepository
    {
        private readonly FoodHubDbContext _context;

        public ProductPhotoCustomRepository(FoodHubDbContext context) : base(context)
        {
            _context = context;
        }

        public IQueryable<ProductPhoto> ReadPhotos()
        {
            var query = _context.ProductPhotos
                .Include(e => e.Product)
                    .ThenInclude(p => p.Restaurant)
                        .ThenInclude(r => r.User);

            return query.AsNoTracking();
        }
    }
}
