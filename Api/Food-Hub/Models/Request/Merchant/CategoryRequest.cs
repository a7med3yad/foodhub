using Food_Hub.Core.Enums;

namespace Food_Hub.Models.Request.Merchant
{
	public class CategoryRequest
	{
		public List<FoodCategory> Categories { get; set; } = new List<FoodCategory>();
	}
}