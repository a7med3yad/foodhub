using Food_Hub.Core.Entities;
using Food_Hub.Core.Interfaces.Repositories;
using Food_Hub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Storage;
using System.Threading.Tasks;
using Attribute = Food_Hub.Core.Entities.Attribute;

namespace Food_Hub.Infrastructure.Implementation.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly FoodHubDbContext _context;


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


        public UnitOfWork(
            FoodHubDbContext context,
            IRepository<Attribute> AttributeRepository,
            IRepository<MeasureUnit> MeasureUnitRepository,
            IRepository<ProductDetailAttribute> ProductDetailsAttributeRepository,
            IRepository<Address> AdressRepository,
            IRepository<Customer> CustomerRepository,
            IRepository<Restaurant> RestaurantRepository,
            IRepository<Order> OrderRepository,
            IRepository<Product> ProductRepository,
            IRepository<ProductDetail> ProductDetailRepository,
            IRepository<ProductOrder> ProductsOrderRepository,
            IRepository<ProductPhoto> ProductPhotoRepository,
            IProductRepository ProductCustomRepository,
            IRestaurantRepository restaurantCustomRepository,
            IUserRepository userCustomRepository,
            IOrderRepository OrderCustomRepository,
            IProductPhotoCustomRepository productPhotoCustomRepository
        )
        {
            _context = context;

            this.AttributeRepository = AttributeRepository;
            this.MeasureUnitRepository = MeasureUnitRepository;
            this.ProductDetailsAttributeRepository = ProductDetailsAttributeRepository;
            this.AdressRepository = AdressRepository;
            this.CustomerRepository = CustomerRepository;
            this.RestaurantRepository = RestaurantRepository;
            this.OrderRepository = OrderRepository;
            this.ProductRepository = ProductRepository;
            this.ProductDetailRepository = ProductDetailRepository;
            this.ProductsOrderRepository = ProductsOrderRepository;
            this.ProductPhotoRepository = ProductPhotoRepository;
            this.ProductCustomRepository = ProductCustomRepository;
            this.RestaurantCustomRepository = restaurantCustomRepository;
            this.UserCustomRepository = userCustomRepository;
            this.OrderCustomRepository = OrderCustomRepository;
            this.productPhotoCustomRepository = productPhotoCustomRepository;
        }

        public async Task<object> BeginTransactionAsync()
        {
            return await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync(object transaction)
        {
            if (transaction is IDbContextTransaction dbTransaction)
            {
                await dbTransaction.CommitAsync();
            }
        }

        public async Task RollbackTransactionAsync(object transaction)
        {
            if (transaction is IDbContextTransaction dbTransaction)
            {
                await dbTransaction.RollbackAsync();
            }
        }

        public async Task<int> saveAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }

    }
}
