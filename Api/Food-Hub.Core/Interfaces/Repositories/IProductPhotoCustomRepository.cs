using Food_Hub.Core.Entities;
using System.Linq;

namespace Food_Hub.Core.Interfaces.Repositories
{
    public interface IProductPhotoCustomRepository : IRepository<ProductPhoto>
    {
        IQueryable<ProductPhoto> ReadPhotos();
    }
}
