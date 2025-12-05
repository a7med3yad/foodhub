using Food_Hub.Core.Enums;

namespace Food_Hub.Application.Models.Input.Customer
{
	public class ShopsPaginationByCategoryInput
	{
		public int Page { get; set; } = 1;
		public int PageSize { get; set; } = 10;
		public RestaurantCategory Category { get; set; }
	}
}