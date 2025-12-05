using Food_Hub.Application.Models.Dto.Photo;

namespace Food_Hub.Application.Models.Dto.Merchant
{
	public class RestaurantProductDto
	{
		public int ProductId { get; set; }
		public string ProductName { get; set; }
		public string ProductDescription { get; set; }

		// بدل List<int>
		public List<ProductDetailAttributeDto> ProductDetailAttributes { get; set; } = new();

		public string Price { get; set; }
		public ICollection<string> ProductCategories { get; set; } = new List<string>();
		public ICollection<ProductPhotosDto> Urls {  get; set; } = new List<ProductPhotosDto>();
	}

}