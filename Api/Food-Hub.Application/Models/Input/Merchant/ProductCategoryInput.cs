using Food_Hub.Core.Enums;

namespace Food_Hub.Application.Models.Input.Merchant
{
	public class ProductCategoryInput
	{
		public int ProductId { get; set; }
		public List<FoodCategory> restaurantCategories { get; set; }
	}
}