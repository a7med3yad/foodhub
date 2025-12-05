using Food_Hub.Core.Enums;

namespace Food_Hub.Application.Models.Input.Merchant
{
	public class CategoryInput
	{
		public string UserId { get; set; }
		public List<RestaurantCategory> restaurantCategories { get; set; } = new List<RestaurantCategory>();

	}
}