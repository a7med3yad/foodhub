using Food_Hub.Application.Abstraction.Customer;
using Food_Hub.Application.Abstraction.InfrastructureRelatedServices;
using Food_Hub.Application.Helpers;
using Food_Hub.Application.Models.Dto;
using Food_Hub.Application.Models.Dto.Customer;
using Food_Hub.Application.Models.Dto.Photo;
using Food_Hub.Application.Models.Input;
using Food_Hub.Application.Models.Input.Customer;
using Food_Hub.Application.Models.Input.Merchant;
using Food_Hub.Application.Models.Response;
using Food_Hub.Core.Entities;
using Food_Hub.Core.Enums;
using Food_Hub.Core.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Linq;
using System.Net;

namespace Food_Hub.Application.Implementation.Customer
{
	public class CustomerService : ICustomerService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly ICacheService _cacheService;

		public CustomerService(IUnitOfWork unitOfWork, ICacheService cacheService)
		{
			_unitOfWork = unitOfWork;
			_cacheService = cacheService;
		}

		#region Orders

		public async Task<ApiResponse> CancelOrder(ItemByIdInput input)
		{
			var order = await _unitOfWork.OrderRepository.FindByContidtionAsync(o => o.OrderId == Convert.ToInt32(input.ItemId));
			if (order == null)
			{
				return ApiResponse.Failure("Order not found");
			}

			order.OrderStatus = OrderState.Cancelled;
			var result = await _unitOfWork.saveAsync();

			if (result <= 0)
				return ApiResponse.Failure("Failed to cancel order");

			// Clear cache for this order

			_cacheService.Remove($"customer_order:{input.ItemId}");
			_cacheService.RemoveByPrefix($"customer_order:list:{order.CustomerId}");

			// Clear merchant caches
			_cacheService.RemoveByPrefix($"merchant_order:{input.ItemId}");
			_cacheService.RemoveByPrefix($"merchant_order:list:{order.MerchantId}");
			_cacheService.RemoveByPrefix($"merchant_customer:list:{order.MerchantId}");



			return ApiResponse.Success("Order cancelled successfully");
		}

		public Task<ApiResponse> EditOrder()
		{
			throw new NotImplementedException();
		}

		public async Task<ApiResponse> PlaceOrder(CreateOrderInput input)
		{
			var transactionObj = await _unitOfWork.BeginTransactionAsync();
			var transaction = transactionObj as IDbContextTransaction;
			try
			{
				var firstItem = input.Items.First();
				//var product = await _unitOfWork.ProductRepository.FindByContidtionAsync(p => p.Id == firstItem.ItemId);
				var product = await _unitOfWork.ProductCustomRepository.ReadProducts().Where(p => p.ProductId == firstItem.ItemId).Select(e =>new { e.Restaurant.UserId}).FirstOrDefaultAsync(); 
				if (product == null)
					return ApiResponse.Failure("Product not found");

				var merchantId = product.UserId;
				var customerAdress =await _unitOfWork.UserCustomRepository.ReadCustomer().Where(e=>e.Id==input.CustomerId).SelectMany(e=>e.Addresses).Where(e=>e.IsDefault==true).Select(e=>e.AddressId).FirstOrDefaultAsync();
				if (customerAdress == 0)
    return ApiResponse.Failure("Customer has no default address");

				var order = new Order
				{
					CustomerId = input.CustomerId,
					MerchantId = merchantId,
					OrderDate = DateTime.UtcNow,
					OrderStatus = OrderState.Pending,
					BillingAddressId = customerAdress,
					CreatedDate = DateTime.UtcNow
				};

				var createdOrder = await _unitOfWork.OrderRepository.CreateAsync(order);
				await _unitOfWork.saveAsync();

				var orderItems = new List<ProductOrder>();
				decimal totalAmount = 0;

				foreach (var item in input.Items)
				{
					var productDetail = await _unitOfWork.ProductDetailRepository.FindByContidtionAsync(pd => pd.ProductId == item.ItemId);
					if (productDetail == null)
						return ApiResponse.Failure($"Product detail not found for product {item.ItemId}");

					var orderItem = new ProductOrder
					{
						OrderId = createdOrder.OrderId,
						ProductDetailId = productDetail.ProductDetailId,
						Quantity = item.Quantity,
						TotalPrice = item.Price * item.Quantity,
					};
					totalAmount += item.Price * item.Quantity;
					orderItems.Add(orderItem);
				}

				await _unitOfWork.ProductsOrderRepository.CreateRangeAsync(orderItems);
				await _unitOfWork.saveAsync();

				createdOrder.Tax = Tax.Apply(totalAmount);
				createdOrder.TotalPrice = totalAmount + createdOrder.Tax;

				_unitOfWork.OrderRepository.Update(createdOrder);
				await _unitOfWork.saveAsync();

				await _unitOfWork.CommitTransactionAsync(transactionObj);

				// Clear customer cache
				_cacheService.RemoveByPrefix($"customer_order:list:{input.CustomerId}");
				//_cacheService.RemoveByPrefix($"customer_order:");
				// Clear merchant cache
				_cacheService.RemoveByPrefix($"merchant_order:list:{merchantId}");
				_cacheService.RemoveByPrefix($"merchant_customer:list:{order.MerchantId}");


				return ApiResponse.Success("Order placed successfully");
			}
			catch (Exception e)
			{
				await _unitOfWork.RollbackTransactionAsync(transactionObj);
				return ApiResponse.Failure($"Failed to place order: {e.Message}");
			}
		}

		public async Task<ApiResponse<PaginationDto<CustomerOrderDto>>> ReadAllOrders(ProductPaginationInput input)
		{
			string cacheKey = $"customer_order:list:{input.UserId}:{input.Page}:{input.PageSize}";
			var cached = _cacheService.Get<PaginationDto<CustomerOrderDto>>(cacheKey);
			if (cached != null)
				return ApiResponse<PaginationDto<CustomerOrderDto>>.Success(cached);

			var OrderQuery = _unitOfWork.OrderCustomRepository.ReadOrdersInclude().Where(e => e.CustomerId == input.UserId);
			var totalCount = await OrderQuery.CountAsync();
			var totalPages = (int)Math.Ceiling(totalCount / (double)input.PageSize);
			var FilterOrderQuery = OrderQuery.Skip((input.Page-1)*input.PageSize).Take(input.PageSize);
			if (totalCount == 0)
			{
				var emptyResult = new PaginationDto<CustomerOrderDto>
				{
					TotalItems = 0,
					TotalPages = 0,
					Items = new List<CustomerOrderDto>()
				};
				_cacheService.Set(cacheKey, emptyResult);
				return ApiResponse<PaginationDto<CustomerOrderDto>>.Success(emptyResult);
			}
			var customerAddresses = await _unitOfWork.UserCustomRepository.ReadCustomer()
											.Where(c => c.Id == input.UserId)
											.SelectMany(c => c.Addresses)
											.ToListAsync();
			var orders = await FilterOrderQuery.Select(e => new CustomerOrderDto
			{
				OrderId = e.OrderId,
				MerchantId = e.MerchantId,
				MerchantName = e.ProductOrders.Select(p => p.ProductDetail.Product.Restaurant.RestaurantName).FirstOrDefault(),
				OrderDate = e.OrderDate,
				TotalAmount = e.TotalPrice,
				Status = e.OrderStatus.ToString(),
				billingAddress = customerAddresses
						.Where(a => a.AddressId == e.BillingAddressId)
						.Select(a => a.StreetAddress)
						.FirstOrDefault(),
				OrderItems = e.ProductOrders.Select(p => new OrderItemDto
				{
					ItemId = p.ProductDetail.Product.ProductId,
					ItemName = p.ProductDetail.Product.ProductName,
					Quantity = p.Quantity,
					Price = p.TotalPrice / p.Quantity
				}).ToList()
			}).ToListAsync();



			var resultDto = new PaginationDto<CustomerOrderDto>
			{
				TotalItems = totalCount,
				TotalPages = totalPages,
				Items = orders
			};

			_cacheService.Set(cacheKey, resultDto);
			return ApiResponse<PaginationDto<CustomerOrderDto>>.Success(resultDto);
		}

		public async Task<ApiResponse<CustomerOrderDto>> ReadOrderById(ItemByIdInput input)
		{
			string cacheKey = $"customer_order:{input.ItemId}";

			var cached = _cacheService.Get<CustomerOrderDto>(cacheKey);
			if (cached != null)
				return ApiResponse<CustomerOrderDto>.Success(cached);

			int orderId = Convert.ToInt32(input.ItemId);

			var orderQuery =
				_unitOfWork.OrderCustomRepository.ReadOrdersInclude()
				.Where(o => o.OrderId == orderId)
				.Select(e => new
				{
					e.OrderId,
					e.MerchantId,
					MerchantName = e.ProductOrders
									.Select(p => p.ProductDetail.Product.Restaurant.RestaurantName)
									.FirstOrDefault(),
					e.OrderDate,
					e.TotalPrice,
					Status = e.OrderStatus.ToString(),
					e.BillingAddressId,
					CustomerId = e.CustomerId,
					OrderItems = e.ProductOrders.Select(p => new OrderItemDto
					{
						ItemId = p.ProductDetail.Product.ProductId,
						ItemName = p.ProductDetail.Product.ProductName,
						Quantity = p.Quantity,
						Price = p.TotalPrice / p.Quantity
					}).ToList()
				});

			var orderData = await orderQuery.FirstOrDefaultAsync();

			if (orderData == null)
				return ApiResponse<CustomerOrderDto>.Failure("Order not found");

			// --------- Retrieve Customer Addresses ----------


			var address = await _unitOfWork.AdressRepository.ReadByIdAsync(orderData.BillingAddressId);
			string billingAddress = address?.StreetAddress ?? "";

			// --------- Build Final DTO ----------
			var orderDto = new CustomerOrderDto
			{
				OrderId = orderData.OrderId,
				MerchantId = orderData.MerchantId,
				MerchantName = orderData.MerchantName,
				OrderDate = orderData.OrderDate,
				TotalAmount = orderData.TotalPrice,
				Status = orderData.Status,
				billingAddress = billingAddress,
				OrderItems = orderData.OrderItems
			};

			_cacheService.Set(cacheKey, orderDto);

			return ApiResponse<CustomerOrderDto>.Success(orderDto);
		}


		#endregion

		#region Products
		public async Task<ApiResponse<PaginationDto<ProductDto>>> ReadAllProducts(ProductPaginationInput input)
		{
			string cacheKey = $"customer_product:list:all:{input.Page}:{input.PageSize}";
			var cached = _cacheService.Get<PaginationDto<ProductDto>>(cacheKey);
			if (cached != null) return ApiResponse<PaginationDto<ProductDto>>.Success(cached);

			var query = _unitOfWork.ProductCustomRepository.ReadProducts();

			var totalCount = await query.CountAsync();
			if (totalCount == 0)
			{
				var emptyResult = new PaginationDto<ProductDto>
				{
					TotalItems = 0,
					TotalPages = 0,
					Items = new List<ProductDto>()
				};
				_cacheService.Set(cacheKey, emptyResult);
				return ApiResponse<PaginationDto<ProductDto>>.Success(emptyResult);
			}
			var totalPages = (int)Math.Ceiling(totalCount / (double)input.PageSize);

			var productDtos = await query
				.Select(e => new ProductDto
				{
					ProductId = e.ProductId,
					ProductName = e.ProductName,
					ProductDescription = e.Description,
					Price = e.ProductDetails
								//.OrderBy(pd => pd.ProductId) // لو في ترتيب معين
								.Select(pd => pd.ProductDetailPrice.ToString())
								.FirstOrDefault() ?? "0",
					Attributes = e.ProductDetails
								//.OrderBy(pd => pd.ProductId)
								.SelectMany(pd => pd.ProductDetailAttributes)
								.Select(pda => new AttributeDto
								{
									Name = pda.Attribute.Name,
									Value = pda.Attribute.Value,
									MeasurementUnit = pda.MeasureUnit.Name
								}).ToList(),
					Urls = e.ProductPhotos
								.Select(p => new ProductPhotosDto
								{
									url = p.ImageUrl,
									isMain = p.IsMain
								}).ToList(),
					ProductCategories = e.ProductCategories
						.Select(pc => pc.Category.CategoryOfProductName)
						.ToList()
				})
				.Skip((input.Page - 1) * input.PageSize)
				.Take(input.PageSize)
				.ToListAsync();
			var resultDto = new PaginationDto<ProductDto>
			{
				TotalItems = totalCount,
				TotalPages = totalPages,
				Items = productDtos
			};

			_cacheService.Set(cacheKey, resultDto);
			return ApiResponse<PaginationDto<ProductDto>>.Success(resultDto);
		}

		public async Task<ApiResponse<ProductDto>> ReadProductById(ItemByIdInput input)
		{
			string cacheKey = $"customer_product:{input.ItemId}";
			var cached = _cacheService.Get<ProductDto>(cacheKey);
			if (cached != null) return ApiResponse<ProductDto>.Success(cached);
			var query = _unitOfWork.ProductCustomRepository.ReadProducts();
			var productDto = await query
	.Where(e => e.ProductId == Convert.ToInt32(input.ItemId))
	.Select(e => new ProductDto
		{
			ProductId = e.ProductId,
			ProductName = e.ProductName,
			ProductDescription = e.Description,
			Price = e.ProductDetails
						.OrderBy(pd => pd.ProductId)
						.Select(pd => pd.ProductDetailPrice.ToString())
						.FirstOrDefault() ?? "0",
			Attributes = e.ProductDetails
						.OrderBy(pd => pd.ProductId)
						.SelectMany(pd => pd.ProductDetailAttributes)
						.Select(pda => new AttributeDto
						{
							Name = pda.Attribute.Name,
							Value = pda.Attribute.Value,
							MeasurementUnit = pda.MeasureUnit.Name
						}).ToList(),
			Urls = e.ProductPhotos
						.Select(p => new ProductPhotosDto
						{
							url = p.ImageUrl,
							isMain = p.IsMain
						}).ToList(),
			ProductCategories = e.ProductCategories
						.Select(pc => pc.Category.CategoryOfProductName)
						.ToList()
		})
		.FirstOrDefaultAsync();

			if (productDto == null) return ApiResponse<ProductDto>.Failure("Product not found");



			_cacheService.Set(cacheKey, productDto);
			return ApiResponse<ProductDto>.Success(productDto);
		}

		public async Task<ApiResponse<PaginationDto<ProductDto>>> ReadProductsByCategory(ProductPaginationByCategoryInput input)
		{
			string cacheKey = $"customer_product:list:category:{input.Category}:{input.Page}:{input.PageSize}";
			var cached = _cacheService.Get<PaginationDto<ProductDto>>(cacheKey);
			if (cached != null) return ApiResponse<PaginationDto<ProductDto>>.Success(cached);

			var query = _unitOfWork.ProductCustomRepository.ReadProducts();
			var filteredQuery = query.Where(p => p.ProductCategories.Any(c => c.CategoryOfProductId == (int)input.Category));
			var totalCount = await filteredQuery.CountAsync();
			var totalPages = (int)Math.Ceiling(totalCount / (decimal)input.PageSize);
			var productDtos = await filteredQuery
				.Select(e => new ProductDto
				{
					ProductId = e.ProductId,
					ProductName = e.ProductName,
					ProductDescription = e.Description,
					Price = (e.ProductDetails.Single().ProductDetailPrice).ToString(),
					Attributes = e.ProductDetails.SelectMany(pd => pd.ProductDetailAttributes).Select(pda => new AttributeDto
					{
						Name = pda.Attribute.Name,
						Value = pda.Attribute.Value,
						MeasurementUnit = pda.MeasureUnit.Name
					}).ToList(),
					ProductCategories = e.ProductCategories.Select(c => c.Category.CategoryOfProductName).ToList(),
					Urls = e.ProductPhotos.Select(pp => new ProductPhotosDto
					{
						url = pp.ImageUrl,
						isMain = pp.IsMain
					}).ToList()

				})
				.Skip((input.Page - 1) * input.PageSize)
				.Take(input.PageSize)
				.ToListAsync();

			var resultDto = new PaginationDto<ProductDto>
			{
				TotalItems = totalCount,
				TotalPages = totalPages,
				Items = productDtos
			};

			_cacheService.Set(cacheKey, resultDto);
			return ApiResponse<PaginationDto<ProductDto>>.Success(resultDto);
		}

		//public async Task<ApiResponse<PaginationDto<ProductDto>>> ReadProductsByShop(ProductPaginationByShopInput input)
		//{
		//	string cacheKey = $"customer_product:list:shop:{input.MerchantId}:{input.Page}:{input.PageSize}";
		//	var user = await _userService.GetByIdAsync(input.MerchantId);
		//	var query = _unitOfWork.ProductCustomRepository.ReadProducts();
		//	var filteredQuery = query.Where(e => e.RestaurantId == input.MerchantId);
		//	var totalCount = await filteredQuery.CountAsync();
		//	var totalPages = (int)Math.Ceiling(totalCount / (decimal)input.PageSize);
		//	var productDtos = await filteredQuery
		//		.Select(e => new ProductDto
		//		{
		//			ProductId = e.ProductId,
		//			ProductName = e.ProductName,
		//			ProductDescription = e.Description,
		//			Price = (e.ProductDetails.Single().ProductDetailPrice).ToString(),
		//			Attributes = e.ProductDetails.SelectMany(pd => pd.ProductDetailAttributes).Select(pda => new AttributeDto
		//			{
		//				Name = pda.Attribute.Name,
		//				Value = pda.Attribute.Value,
		//				MeasurementUnit = pda.MeasureUnit.Name
		//			}).ToList(),
		//			ProductCategories = e.ProductCategories.Select(c => c.Category.CategoryOfProductName).ToList(),
		//			Urls = e.ProductPhotos.Select(pp => new ProductPhotosDto
		//			{
		//				url = pp.ImageUrl,
		//				isMain = pp.IsMain
		//			}).ToList()

		//		})
		//		.Skip((input.Page - 1) * input.PageSize)
		//		.Take(input.PageSize)
		//		.ToListAsync();


		//	var resultDto = new PaginationDto<ProductDto>
		//	{
		//		TotalItems = totalCount,
		//		TotalPages = totalPages,
		//		Items = productDtos
		//	};
		//	_cacheService.Set(cacheKey, resultDto);
		//	return ApiResponse<PaginationDto<ProductDto>>.Success(resultDto);
		//}
		#endregion

		#region Shops

		public async Task<ApiResponse<PaginationDto<ShopDto>>> ReadAllShops(ProductPaginationInput input)
		{
			string cacheKey = $"customer_merchant:list:all:{input.Page}:{input.PageSize}";
			var cached = _cacheService.Get<PaginationDto<ShopDto>>(cacheKey);
			if (cached != null) return ApiResponse<PaginationDto<ShopDto>>.Success(cached);

			var query = _unitOfWork.RestaurantCustomRepository.ReadRestaurants();
			var totalCount = await query.CountAsync();
			if (totalCount == 0)
			{
				var emptyResult = new PaginationDto<ShopDto>
				{
					TotalItems = 0,
					TotalPages = 0,
					Items = new List<ShopDto>()
				};
				_cacheService.Set(cacheKey, emptyResult);
				return ApiResponse<PaginationDto<ShopDto>>.Success(emptyResult);
			}
			var totalPages = (int)Math.Ceiling(totalCount / (double)input.PageSize);
			var shopDtos = await query
				.Select(e => new ShopDto
				{
					ShopId = e.UserId,
					ShopName = e.RestaurantName,
					ShopDescription = e.RestaurantDescription,
					Categories = e.RestaurantCategories
					.Select(c => ((Food_Hub.Core.Enums.RestaurantCategory)c.CategoryOfRestaurantId).ToString())
					.ToList(),
					url=e.User.UserPhoto.Url ?? null
				})
				.Skip((input.Page - 1) * input.PageSize)
				.Take(input.PageSize)
				.ToListAsync();

			var resultDto = new PaginationDto<ShopDto>
			{
				TotalItems = totalCount,
				TotalPages = totalPages,
				Items = shopDtos
			};

			_cacheService.Set(cacheKey, resultDto);
			return ApiResponse<PaginationDto<ShopDto>>.Success(resultDto);
		}

		public async Task<ApiResponse<ShopDto>> ReadShopById(ItemByIdInput input)
		{
			string cacheKey = $"customer_merchant:{input.ItemId}";
			var cached = _cacheService.Get<ShopDto>(cacheKey);
			if (cached != null) return ApiResponse<ShopDto>.Success(cached);
			var query = _unitOfWork.RestaurantCustomRepository.ReadRestaurants();
			var filteredQuery = query.Where(e => e.UserId == input.ItemId);
			var shopDto =await filteredQuery.Select(e => new ShopDto
			{
				ShopId = e.UserId,
				ShopName = e.RestaurantName,
				ShopDescription = e.RestaurantDescription,
				Categories = e.RestaurantCategories
				.Select(c => ((Food_Hub.Core.Enums.RestaurantCategory)c.CategoryOfRestaurantId).ToString())
				.ToList(),
				url = e.User.UserPhoto.Url ?? null
			}).FirstOrDefaultAsync();

			if (shopDto == null) return ApiResponse<ShopDto>.Failure("Shop not found");


			_cacheService.Set(cacheKey, shopDto);
			return ApiResponse<ShopDto>.Success(shopDto);
		}

		public async Task<ApiResponse<PaginationDto<ShopDto>>> ReadShopsByCategory(ShopsPaginationByCategoryInput input)
		{
			string cacheKey = $"customer_merchant:list:category:{input.Category}:{input.Page}:{input.PageSize}";
			var cached = _cacheService.Get<PaginationDto<ShopDto>>(cacheKey);
			if (cached != null) return ApiResponse<PaginationDto<ShopDto>>.Success(cached);
			var query = _unitOfWork.RestaurantCustomRepository.ReadRestaurants();
			var filteredQuery = query.Where(e=>e.RestaurantCategories.Any(c => c.CategoryOfRestaurantId == (int)input.Category));
			var totalCount = await filteredQuery.CountAsync();
			if (totalCount == 0)
			{
				var emptyResult = new PaginationDto<ShopDto>
				{
					TotalItems = 0,
					TotalPages = 0,
					Items = new List<ShopDto>()
				};
				_cacheService.Set(cacheKey, emptyResult);
				return ApiResponse<PaginationDto<ShopDto>>.Success(emptyResult);
			}
			var totalPages = (int)Math.Ceiling(totalCount / (double)input.PageSize);
			var shopDtos = await filteredQuery
				.Select(e => new ShopDto
				{
					ShopId = e.UserId,
					ShopName = e.RestaurantName,
					ShopDescription = e.RestaurantDescription,
					Categories = e.RestaurantCategories
					.Select(c => ((Food_Hub.Core.Enums.RestaurantCategory)c.CategoryOfRestaurantId).ToString())
					.ToList(),
					url = e.User.UserPhoto.Url ?? null
				})
				.Skip((input.Page - 1) * input.PageSize)
				.Take(input.PageSize)
				.ToListAsync();
			//var (shops, totalCount, totalPages) = await _unitOfWork.MerchantRepository.PaginationAsync(input.Page, input.PageSize, m => m.TblRestaurantCategories.Any(c => c.categoryid == (int)input.Category));



			//		var shopDtos = shops.Select(shop => new ShopDto
			//		{
			//			ShopId = shop.UserId,
			//			ShopName = shop.StoreName,
			//			ShopDescription = shop.StoreDescription,
			//			Categories = shop.TblRestaurantCategories
			//.Select(c => ((RestaurantCategory)c.categoryid).ToString())
			//.ToList(),
			//			url = shop.User?.UserPhoto?.Url ?? null

			//		}).ToList();

			var resultDto = new PaginationDto<ShopDto>
			{
				TotalItems = totalCount,
				TotalPages = totalPages,
				Items = shopDtos
			};

			_cacheService.Set(cacheKey, resultDto);
			return ApiResponse<PaginationDto<ShopDto>>.Success(resultDto);
		}


		#endregion
	}
}
