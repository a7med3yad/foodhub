using Food_Hub.Core.Enums;
using Microsoft.AspNetCore.Http;

namespace Food_Hub.Application.Models.Input.Photo
{
	public class AddPhotoInput
	{
		public string Id { get; set; }
		public IFormFile file { get; set; }
		public UserType UserType { get; set; }
	}
}