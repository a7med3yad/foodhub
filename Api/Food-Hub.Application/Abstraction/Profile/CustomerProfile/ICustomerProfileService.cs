using Food_Hub.Application.Models.Dto.Profile.Customer;
using Food_Hub.Application.Models.Input.Profile.Customer;
using Food_Hub.Application.Models.Response;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Food_Hub.Application.Abstraction.Profile.CustomerProfile
{
	public interface ICustomerProfileService
	{
		Task<ApiResponse<CustomerProfileDto>> GetCustomerProfile(CustomerGetCustomerProfileInput input);
		Task<ApiResponse> AddAdress(CustomerAddAdressInput input);
		Task<ApiResponse> RemoveAdress(CustomerRemoveAdressInput input);
		Task<ApiResponse> MakeAdressDefault(CustomerMakeAdressDefaultInput input);
		Task<ApiResponse<string>> UpdateCustomerPhoto(string userId, IFormFile file);
		Task<ApiResponse> UpdateCustomerProfile(CustomerUpdateProfileInput input);
	}
}
