using Food_Hub.Application.Models.Dto;
using Food_Hub.Application.Models.Dto.Customer;
using Food_Hub.Application.Models.Dto.Merchant;
using Food_Hub.Application.Models.Input;
using Food_Hub.Application.Models.Input.Merchant;
using Food_Hub.Application.Models.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Food_Hub.Application.Abstraction.Merchant;

public interface IMerchantService
{
	Task<ApiResponse<CreateProductDto>> CreateProductAsync(ProductInput request);
	Task<ApiResponse<RestaurantProductDto>> ReadProductByIdAsync(int productId);
	Task<ApiResponse<PaginationDto<RestaurantProductDto>>> ReadAllProductsAsync(ProductPaginationInput input);
	Task<ApiResponse> UpdateProductAsync(ProductUpdateInput input);
	Task<ApiResponse> DeleteProductAsync(int productId);
	Task<ApiResponse> AddProductAttributeAsync(int productDetailId, AttributeCreateInput attributes);
	Task<ApiResponse> RemoveProductAttributeAsync(int productDetailId, AttributeDeleteInput attributes);
	Task<ApiResponse<PaginationDto<RestaurantOrderDto>>> ReadAllOrdersAsync(ProductPaginationInput input);
	Task <ApiResponse<RestaurantOrderDto>> ReadOrderByIdAsync(int orderId);
	Task <ApiResponse> UpdateOrderStatusAsync(int orderId, OrderStatusUpdateInput input);
	Task<ApiResponse<PaginationDto<CustomerDto>>> ReadAllPurchasedCustomersAsync(ProductPaginationInput input);
	Task<ApiResponse> AddProductCategoriesAsync(ProductCategoryInput categoryInput);
	Task<ApiResponse> RemoveProductCategoriesAsync(ProductCategoryInput categoryInput);
}
