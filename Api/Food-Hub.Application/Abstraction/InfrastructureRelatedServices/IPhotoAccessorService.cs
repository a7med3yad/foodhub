using Food_Hub.Application.Models.Dto.Photo;
using Food_Hub.Application.Models.Input.Photo;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Food_Hub.Application.Abstraction.InfrastructureRelatedServices
{
	public interface IPhotoAccessorService
	{
		Task<PhotoResultDto> AddPhoto(AddPhotoInput input);
		Task<List<PhotoResultDto>> AddProductPhotos(AddProductPhotosInput input);
		Task<string> DeletePhoto(string publicId);
	}
}
