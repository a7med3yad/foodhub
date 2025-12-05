using Food_Hub.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Attribute = Food_Hub.Core.Entities.Attribute;

namespace Food_Hub.Core.Interfaces.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        public IRepository<Attribute> AttributeRepository { get; }
        public IRepository<MeasureUnit> MeasureUnitRepository { get; }
        public IRepository<ProductDetailAttribute> ProductDetailsAttributeRepository { get; }
        public IRepository<Address> AdressRepository { get; }
        public IRepository<Customer> CustomerRepository { get; }
        public IRepository<Restaurant> RestaurantRepository { get; }
        public IRepository<Order> OrderRepository { get; }
        public IRepository<Product> ProductRepository { get; }
        public IRepository<ProductDetail> ProductDetailRepository { get; }
        public IRepository<ProductOrder> ProductsOrderRepository { get; }
        public IRepository<ProductPhoto> ProductPhotoRepository { get; }
        public IProductRepository ProductCustomRepository { get; }
        public IRestaurantRepository RestaurantCustomRepository { get; }
        public IUserRepository UserCustomRepository { get; }
        public IOrderRepository OrderCustomRepository { get; }
        public IProductPhotoCustomRepository productPhotoCustomRepository { get; }

        Task<int> saveAsync();
        Task<object> BeginTransactionAsync();
        Task CommitTransactionAsync(object transaction);
        Task RollbackTransactionAsync(object transaction);
    }
}
