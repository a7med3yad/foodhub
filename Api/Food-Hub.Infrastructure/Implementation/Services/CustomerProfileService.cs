using Food_Hub.Application.Abstraction.InfrastructureRelatedServices;
using Food_Hub.Application.Abstraction.Profile.CustomerProfile;
using Food_Hub.Application.Models.Dto.Profile.Customer;
using Food_Hub.Application.Models.Input.Photo;
using Food_Hub.Application.Models.Input.Profile.Customer;
using Food_Hub.Application.Models.Response;
using Food_Hub.Core.Entities;
using Food_Hub.Core.Enums;
using Food_Hub.Core.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Food_Hub.Infrastructure.Implementation.Services
{
	/// <summary>
	/// Customer profile service that handles customer profile operations
	/// using UnitOfWork/repositories and photo upload via S3.
	/// </summary>
	public class CustomerProfileService : ICustomerProfileService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IPhotoAccessorService _photoAccessor;
		private readonly ICacheService _cacheService;

		public CustomerProfileService(
			IUnitOfWork unitOfWork,
			IPhotoAccessorService photoAccessor,
			ICacheService cacheService)
		{
			_unitOfWork = unitOfWork;
			_photoAccessor = photoAccessor;
			_cacheService = cacheService;
		}

		public async Task<ApiResponse<CustomerProfileDto>> GetCustomerProfile(CustomerGetCustomerProfileInput input)
		{
			string cacheKey = $"customer_profile:{input.UserId}";
			var cached = _cacheService.Get<CustomerProfileDto>(cacheKey);
			if (cached != null)
				return ApiResponse<CustomerProfileDto>.Success(cached);

			var user = await _unitOfWork.UserCustomRepository
				.ReadCustomer()
				.Where(u => u.Id == input.UserId)
				.Select(u => new CustomerProfileDto
				{
					UserId = u.Id,
					Email = u.Email,
					PhoneNumber = u.PhoneNumber,
					FirstName = u.Customer.FirstName,
					LastName = u.Customer.LastName,
					Gender = u.Customer.Gender,
					DateOfBirth = u.Customer.DateOfBirth,
					ProfilePhotoUrl = u.UserPhoto != null ? u.UserPhoto.Url : null,
					Addresses = u.Addresses.Select(a => new CustomerAddressDto
					{
						AddressId = a.AddressId,
						StreetAddress = a.StreetAddress,
						City = a.City,
						State = a.State,
						ZipCode = a.PostalCode,
						Country = a.Country,
						IsDefault = a.IsDefault ?? false
					}).ToList()
				})
				.FirstOrDefaultAsync();

			if (user == null)
				return ApiResponse<CustomerProfileDto>.Failure("Customer not found");

			_cacheService.Set(cacheKey, user);
			return ApiResponse<CustomerProfileDto>.Success(user);
		}

		public async Task<ApiResponse> AddAdress(CustomerAddAdressInput input)
		{
			var user = await _unitOfWork.UserCustomRepository.FindByContidtionAsync(u => u.Id == input.UserId);
			if (user == null)
				return ApiResponse.Failure("User not found");

			// If this is the first address or marked as default, set it as default
			var existingAddresses = await _unitOfWork.AdressRepository
				.FindAllByContidtionAsync(a => a.UserId == input.UserId);

			bool isFirstAddress = !existingAddresses.Any();

			var address = new Address
			{
				UserId = input.UserId,
				StreetAddress = input.StreetAddress,
				City = input.City,
				State = input.State,
				PostalCode = input.PostalCode,
				Country = input.Country,
				IsDefault = input.IsDefault || isFirstAddress
			};

			// If marking this as default, unmark all others
			if (address.IsDefault == true || address.IsDefault == null)
			{
				foreach (var addr in existingAddresses)
				{
					addr.IsDefault = false;
					_unitOfWork.AdressRepository.Update(addr);
				}
			}

			await _unitOfWork.AdressRepository.CreateAsync(address);
			await _unitOfWork.saveAsync();

			// Clear cache
			_cacheService.Remove($"customer_profile:{input.UserId}");

			return ApiResponse.Success("Address added successfully");
		}

		public async Task<ApiResponse> RemoveAdress(CustomerRemoveAdressInput input)
		{
			var address = await _unitOfWork.AdressRepository.ReadByIdAsync(input.AddressId);
			if (address == null)
				return ApiResponse.Failure("Address not found");

			if (address.UserId != input.UserId)
				return ApiResponse.Failure("Unauthorized");

			_unitOfWork.AdressRepository.Delete(address);
			await _unitOfWork.saveAsync();

			// Clear cache
			_cacheService.Remove($"customer_profile:{input.UserId}");

			return ApiResponse.Success("Address removed successfully");
		}

		public async Task<ApiResponse> MakeAdressDefault(CustomerMakeAdressDefaultInput input)
		{
			var address = await _unitOfWork.AdressRepository.ReadByIdAsync(input.AddressId);
			if (address == null)
				return ApiResponse.Failure("Address not found");

			if (address.UserId != input.UserId)
				return ApiResponse.Failure("Unauthorized");

			// Unmark all other addresses as non-default
			var allAddresses = await _unitOfWork.AdressRepository
				.FindAllByContidtionAsync(a => a.UserId == input.UserId);

			foreach (var addr in allAddresses)
			{
				addr.IsDefault = false;
				_unitOfWork.AdressRepository.Update(addr);
			}

			// Mark this one as default
			address.IsDefault = true;
			_unitOfWork.AdressRepository.Update(address);
			await _unitOfWork.saveAsync();

			// Clear cache
			_cacheService.Remove($"customer_profile:{input.UserId}");

			return ApiResponse.Success("Default address updated successfully");
		}

		/// <summary>
		/// Updates customer profile photo by uploading to S3
		/// </summary>
		public async Task<ApiResponse<string>> UpdateCustomerPhoto(string userId, Microsoft.AspNetCore.Http.IFormFile file)
		{
			var user = await _unitOfWork.UserCustomRepository
				.ReadCustomer()
				.Where(u => u.Id == userId)
				.FirstOrDefaultAsync();

			if (user == null)
				return ApiResponse<string>.Failure("User not found");

			// Upload to S3
			var uploadResult = await _photoAccessor.AddPhoto(new AddPhotoInput
			{
				file = file,
				UserType = UserType.Customer
			});

			if (!uploadResult.IsSuccess)
				return ApiResponse<string>.Failure(uploadResult.Message);

			// Update or create UserPhoto
			if (user.UserPhoto == null)
			{
				user.UserPhoto = new UserPhoto
				{
					UserId = userId,
					Url = uploadResult.Url
				};
			}
			else
			{
				// Optionally delete old photo from S3
				if (!string.IsNullOrEmpty(user.UserPhoto.Url))
				{
					// Extract key from URL or use PublicId if stored
					// For simplicity, we'll just overwrite
				}
				user.UserPhoto.Url = uploadResult.Url;
			}

			await _unitOfWork.saveAsync();

			// Clear cache
			_cacheService.Remove($"customer_profile:{userId}");

			return ApiResponse<string>.Success(uploadResult.Url, "Photo updated successfully");
		}

		/// <summary>
		/// Updates customer profile info (name, phone, etc.)
		/// </summary>
		public async Task<ApiResponse> UpdateCustomerProfile(CustomerUpdateProfileInput input)
		{
			var user = await _unitOfWork.UserCustomRepository
				.ReadCustomer()
				.Where(u => u.Id == input.UserId)
				.FirstOrDefaultAsync();

			if (user == null)
				return ApiResponse.Failure("User not found");

			// Update customer info
			user.Customer.FirstName = input.FirstName ?? user.Customer.FirstName;
			user.Customer.LastName = input.LastName ?? user.Customer.LastName;
			user.Customer.Gender = input.Gender ?? user.Customer.Gender;

			if (input.DateOfBirth.HasValue)
				user.Customer.DateOfBirth = input.DateOfBirth.Value;

			// Update phone if provided
			if (!string.IsNullOrEmpty(input.PhoneNumber))
				user.PhoneNumber = input.PhoneNumber;

			await _unitOfWork.saveAsync();

			// Clear cache
			_cacheService.Remove($"customer_profile:{input.UserId}");

			return ApiResponse.Success("Profile updated successfully");
		}
	}
}
