using Microsoft.AspNetCore.Http;

namespace Food_Hub.Models.Request.Photo
{
	public class AddProductPhotosRequest
	{
		public IFormFileCollection Files { get; set; }
		public int ProductId { get; set; }
	}
}