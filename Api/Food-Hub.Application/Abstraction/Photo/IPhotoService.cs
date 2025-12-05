using Food_Hub.Application.Models.Dto.Photo;
using Food_Hub.Application.Models.Input.Photo;
using Food_Hub.Application.Models.Response;

namespace Food_Hub.Application.Abstraction.Photo
{
	public interface IPhotoService
	{
		public Task<ApiResponse<GetPhotoDto>> ReadUserPhoto(GetUserPhotoInput input);

		//public Task<ApiResponse> AddUserPhoto(AddPhotoInput input);
		public Task<ApiResponse<List<GetPhotosDto>>> AddProuctPhotos(AddProductPhotosInput input);
		public Task<ApiResponse> SetProductPhotoMain(SetPhotoMainInput input);


	}
}
