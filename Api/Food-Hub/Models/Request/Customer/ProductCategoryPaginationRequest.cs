using Food_Hub.Core.Enums;

namespace Food_Hub.Models.Request.Customer
{
	public class ProductCategoryPaginationRequest
	{
		public int PageNumber { get; set; } = 1;
		public int PageSize { get; set; } = 10;
		public FoodCategory Category { get; set; }

	}
}