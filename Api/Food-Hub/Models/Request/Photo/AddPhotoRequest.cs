using Microsoft.AspNetCore.Http;

namespace Food_Hub.Models.Request.Photo
{
	public class AddPhotoRequest
	{
		public IFormFile file { get; set; }

	}
}
