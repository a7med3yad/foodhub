using Food_Hub.Core.Entities;
using System.Linq;

namespace Food_Hub.Core.Interfaces.Repositories
{
    public interface IUserRepository : IRepository<ApplicationUser>
    {
        IQueryable<ApplicationUser> ReadMerchants();
        IQueryable<ApplicationUser> ReadCustomer();
    }
}
