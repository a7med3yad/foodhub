using Food_Hub.Application.Abstraction.InfrastructureRelatedServices;
using Food_Hub.Application.Abstraction.Profile.MerchantProfile;
using Food_Hub.Application.Models.Dto.Profile.Merchant;
using Food_Hub.Application.Models.Input.Photo;
using Food_Hub.Application.Models.Input.Profile.Merchant;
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
	/// Merchant profile service that handles merchant/restaurant profile operations
	/// using UnitOfWork/repositories and photo upload via S3.
	/// </summary>
	public class MerchantProfileService : IMerchantProfileService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IPhotoAccessorService _photoAccessor;
		private readonly ICacheService _cacheService;

		public MerchantProfileService(
			IUnitOfWork unitOfWork,
			IPhotoAccessorService photoAccessor,
			ICacheService cacheService)
		{
			_unitOfWork = unitOfWork;
			_photoAccessor = photoAccessor;
			_cacheService = cacheService;
		}

		public async Task<ApiResponse<MerchantProfileDto>> GetMerchantProfile(MerchantProfileInput input)
		{
			string cacheKey = $"merchant_profile:{input.UserId}";
			var cached = _cacheService.Get<MerchantProfileDto>(cacheKey);
			if (cached != null)
				return ApiResponse<MerchantProfileDto>.Success(cached);

			var user = await _unitOfWork.UserCustomRepository
				.ReadMerchants()
				.Where(u => u.Id == input.UserId)
				.Select(u => new MerchantProfileDto
				{
					UserId = u.Id,
					Email = u.Email,
					PhoneNumber = u.PhoneNumber,
					ProfilePhotoUrl = u.UserPhoto != null ? u.UserPhoto.Url : null,
					RestaurantName = u.Restaurant.RestaurantName,
					RestaurantDescription = u.Restaurant.RestaurantDescription,
					RestaurantImageUrl = u.Restaurant.ImageUrl,
					IsOpen = u.Restaurant.IsOpen,
					CreatedAt = u.Restaurant.CreatedAt,
					Addresses = u.Addresses.Select(a => new MerchantAddressDto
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
				return ApiResponse<MerchantProfileDto>.Failure("Merchant not found");

			_cacheService.Set(cacheKey, user);
			return ApiResponse<MerchantProfileDto>.Success(user);
		}

		public async Task<ApiResponse> AddAdress(MerchantAddAdressInput input)
		{
			// User existence check removed - address FK constraint will handle validation
			// Get existing addresses for this merchant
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

			if (address.IsDefault == true)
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
			_cacheService.Remove($"merchant_profile:{input.UserId}");

			return ApiResponse.Success("Address added successfully");
		}

		public async Task<ApiResponse> RemoveAdress(MerchantRemoveAdressInput input)
		{
			var address = await _unitOfWork.AdressRepository.ReadByIdAsync(input.AddressId);
			if (address == null)
				return ApiResponse.Failure("Address not found");

			if (address.UserId != input.UserId)
				return ApiResponse.Failure("Unauthorized");

			_unitOfWork.AdressRepository.Delete(address);
			await _unitOfWork.saveAsync();

			// Clear cache
			_cacheService.Remove($"merchant_profile:{input.UserId}");

			return ApiResponse.Success("Address removed successfully");
		}

		/// <summary>
		/// Updates merchant profile photo (avatar/logo) by uploading to S3
		/// </summary>
		public async Task<ApiResponse<string>> UpdateMerchantPhoto(string userId, Microsoft.AspNetCore.Http.IFormFile file)
		{
			var user = await _unitOfWork.UserCustomRepository
				.ReadMerchants()
				.Where(u => u.Id == userId)
				.FirstOrDefaultAsync();

			if (user == null)
				return ApiResponse<string>.Failure("User not found");

			// Upload to S3 in merchants folder
			var uploadResult = await _photoAccessor.AddPhoto(new AddPhotoInput
			{
				file = file,
				UserType = UserType.Merchant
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
				user.UserPhoto.Url = uploadResult.Url;
			}

			await _unitOfWork.saveAsync();

			// Clear cache
			_cacheService.Remove($"merchant_profile:{userId}");
			_cacheService.RemoveByPrefix($"customer_merchant:");

			return ApiResponse<string>.Success(uploadResult.Url, "Photo updated successfully");
		}

		/// <summary>
		/// Updates restaurant info (name, description, cover image URL, etc.)
		/// </summary>
		public async Task<ApiResponse> UpdateRestaurantInfo(MerchantUpdateRestaurantInput input)
		{
			var user = await _unitOfWork.UserCustomRepository
				.ReadMerchants()
				.Where(u => u.Id == input.UserId)
				.FirstOrDefaultAsync();

			if (user == null || user.Restaurant == null)
				return ApiResponse.Failure("Merchant or restaurant not found");

			// Update restaurant info
			user.Restaurant.RestaurantName = input.RestaurantName ?? user.Restaurant.RestaurantName;
			user.Restaurant.RestaurantDescription = input.RestaurantDescription ?? user.Restaurant.RestaurantDescription;
			user.Restaurant.IsOpen = input.IsOpen ?? user.Restaurant.IsOpen;

			await _unitOfWork.saveAsync();

			// Clear cache
			_cacheService.Remove($"merchant_profile:{input.UserId}");
			_cacheService.RemoveByPrefix($"customer_merchant:");

			return ApiResponse.Success("Restaurant info updated successfully");
		}

		/// <summary>
		/// Updates restaurant cover image by uploading to S3
		/// </summary>
		public async Task<ApiResponse<string>> UpdateRestaurantCoverImage(string userId, Microsoft.AspNetCore.Http.IFormFile file)
		{
			var user = await _unitOfWork.UserCustomRepository
				.ReadMerchants()
				.Where(u => u.Id == userId)
				.FirstOrDefaultAsync();

			if (user == null || user.Restaurant == null)
				return ApiResponse<string>.Failure("Merchant or restaurant not found");

			// Upload to S3 in merchants folder
			var uploadResult = await _photoAccessor.AddPhoto(new AddPhotoInput
			{
				file = file,
				UserType = UserType.Merchant
			});

			if (!uploadResult.IsSuccess)
				return ApiResponse<string>.Failure(uploadResult.Message);

			// Update restaurant ImageUrl
			user.Restaurant.ImageUrl = uploadResult.Url;

			await _unitOfWork.saveAsync();

			// Clear cache
			_cacheService.Remove($"merchant_profile:{userId}");
			_cacheService.RemoveByPrefix($"customer_merchant:");

			return ApiResponse<string>.Success(uploadResult.Url, "Restaurant cover image updated successfully");
		}
	}
}
