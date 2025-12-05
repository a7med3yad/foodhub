using Food_Hub.Application.Models.Dto.Profile.Merchant;
using Food_Hub.Application.Models.Input.Profile.Customer;
using Food_Hub.Application.Models.Input.Profile.Merchant;
using Food_Hub.Application.Models.Response;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Food_Hub.Application.Abstraction.Profile.MerchantProfile
{
	public interface IMerchantProfileService
	{
		Task<ApiResponse<MerchantProfileDto>> GetMerchantProfile(MerchantProfileInput input);
		Task<ApiResponse> AddAdress(MerchantAddAdressInput input);
		Task<ApiResponse> RemoveAdress(MerchantRemoveAdressInput input);
		Task<ApiResponse<string>> UpdateMerchantPhoto(string userId, IFormFile file);
		Task<ApiResponse> UpdateRestaurantInfo(MerchantUpdateRestaurantInput input);
		Task<ApiResponse<string>> UpdateRestaurantCoverImage(string userId, IFormFile file);
	}
}
