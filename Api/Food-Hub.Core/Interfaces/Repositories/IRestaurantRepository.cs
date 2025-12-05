using Food_Hub.Core.Entities;
using System.Linq;

namespace Food_Hub.Core.Interfaces.Repositories
{
    public interface IRestaurantRepository : IRepository<Restaurant>
    {
        IQueryable<Restaurant> ReadRestaurants();
        IQueryable<Restaurant> ReadRestaurantsInclude();
    }
}
