using Microsoft.AspNetCore.Http;

namespace Food_Hub.Models.Request.Photo
{
	public class AddMerchantPhotoRequest
	{
		public IFormFile file { get; set; }
		public string MerchantId { get; set; }
	}
}