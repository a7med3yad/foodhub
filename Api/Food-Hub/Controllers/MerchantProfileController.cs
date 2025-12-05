using Food_Hub.Models.Request.Profile.Merchant;
using Food_Hub.Application.Abstraction.Profile.MerchantProfile;
using Food_Hub.Application.Models.Input.Profile.Merchant;
using Food_Hub.Core.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Food_Hub.Controllers
{
	/// <summary>
	/// Provides profile management operations for merchants, including 
	/// retrieving profile information, managing merchant addresses, and restaurant management.
	/// </summary>
	/// <remarks>
	/// All endpoints require Bearer authentication with the <c>Merchant</c> role from Cognito.
	/// </remarks>
	[Route("api/[controller]")]
	[ApiController]
	[Authorize(Policy = "MerchantOnly")]
	public class MerchantProfileController : ControllerBase
	{
		private readonly IMerchantProfileService _service;

		public MerchantProfileController(IMerchantProfileService service)
		{
			_service = service;
		}

		#region Get Profile

		/// <summary>
		/// Retrieves the profile information of the authenticated merchant.
		/// </summary>
		/// <returns>Merchant profile data.</returns>
		/// <response code="200">Profile retrieved successfully.</response>
		/// <response code="400">Failed to retrieve profile.</response>
		[HttpGet("get-merchant-profile")]
		public async Task<IActionResult> GetProfile()
		{
			// Get userId from Cognito "sub" claim
			var userId = User.FindFirst("sub")?.Value;
			if (string.IsNullOrEmpty(userId))
				return Unauthorized("User ID not found in token");

			var result = await _service.GetMerchantProfile(new MerchantProfileInput
			{
				UserId = userId
			});

			if (!result.IsSuccess)
				return BadRequest(result.Message);

			return Ok(result.Data);
		}

		#endregion

		#region Update Restaurant Info

		/// <summary>
		/// Updates restaurant information (name, description, open status)
		/// </summary>
		/// <param name="request">Restaurant update data</param>
		/// <returns>Status message.</returns>
		/// <response code="200">Restaurant info updated successfully.</response>
		/// <response code="400">Failed to update restaurant info.</response>
		[HttpPut("update-restaurant")]
		public async Task<IActionResult> UpdateRestaurant([FromBody] MerchantUpdateRestaurantInput request)
		{
			var userId = User.FindFirst("sub")?.Value;
			if (string.IsNullOrEmpty(userId))
				return Unauthorized("User ID not found in token");

			request.UserId = userId; // Override to ensure security

			var result = await _service.UpdateRestaurantInfo(request);

			if (!result.IsSuccess)
				return BadRequest(result.Message);

			return Ok(result.Message);
		}

		#endregion

		#region Upload Merchant Photo

		/// <summary>
		/// Uploads a profile photo for the merchant (to S3)
		/// </summary>
		/// <param name="file">Image file to upload</param>
		/// <returns>URL of the uploaded photo.</returns>
		/// <response code="200">Photo uploaded successfully.</response>
		/// <response code="400">Failed to upload photo.</response>
		[HttpPost("upload-photo")]
		public async Task<IActionResult> UploadPhoto(IFormFile file)
		{
			var userId = User.FindFirst("sub")?.Value;
			if (string.IsNullOrEmpty(userId))
				return Unauthorized("User ID not found in token");

			if (file == null || file.Length == 0)
				return BadRequest("No file uploaded");

			var result = await _service.UpdateMerchantPhoto(userId, file);

			if (!result.IsSuccess)
				return BadRequest(result.Message);

			return Ok(new { photoUrl = result.Data, message = result.Message });
		}

		#endregion

		#region Upload Restaurant Cover Image

		/// <summary>
		/// Uploads a cover image for the restaurant (to S3)
		/// </summary>
		/// <param name="file">Image file to upload</param>
		/// <returns>URL of the uploaded cover image.</returns>
		/// <response code="200">Cover image uploaded successfully.</response>
		/// <response code="400">Failed to upload cover image.</response>
		[HttpPost("upload-restaurant-cover")]
		public async Task<IActionResult> UploadRestaurantCover(IFormFile file)
		{
			var userId = User.FindFirst("sub")?.Value;
			if (string.IsNullOrEmpty(userId))
				return Unauthorized("User ID not found in token");

			if (file == null || file.Length == 0)
				return BadRequest("No file uploaded");

			var result = await _service.UpdateRestaurantCoverImage(userId, file);

			if (!result.IsSuccess)
				return BadRequest(result.Message);

			return Ok(new { imageUrl = result.Data, message = result.Message });
		}

		#endregion

		#region Add Address

		/// <summary>
		/// Adds a new address to the merchant's profile.
		/// </summary>
		/// <param name="request">Address details to add.</param>
		/// <returns>Status message.</returns>
		/// <response code="200">Address added successfully.</response>
		/// <response code="400">Failed to add address.</response>
		[HttpPost("add-adress")]
		public async Task<IActionResult> Post([FromBody] MerchantAddAdressRequest request)
		{
			var userId = User.FindFirst("sub")?.Value;
			if (string.IsNullOrEmpty(userId))
				return Unauthorized("User ID not found in token");

			var result = await _service.AddAdress(new MerchantAddAdressInput
			{
				UserId = userId,
				StreetAddress = request.StreetAddress,
				City = request.City,
				State = request.State,
				PostalCode = request.PostalCode,
				Country = request.Country,
				IsDefault = request.IsDefault
			});

			if (!result.IsSuccess)
				return BadRequest(result.Message);

			return Ok(result.Message);
		}

		#endregion

		#region Delete Address

		/// <summary>
		/// Deletes a specific address from the merchant's profile.
		/// </summary>
		/// <param name="id">ID of the address to delete.</param>
		/// <returns>Status message.</returns>
		/// <response code="200">Address deleted successfully.</response>
		/// <response code="400">Failed to delete address.</response>
		[HttpDelete("delete-adress/{id}")]
		public async Task<IActionResult> Delete(int id)
		{
			var userId = User.FindFirst("sub")?.Value;
			if (string.IsNullOrEmpty(userId))
				return Unauthorized("User ID not found in token");

			var result = await _service.RemoveAdress(new MerchantRemoveAdressInput
			{
				UserId = userId,
				AddressId = id
			});

			if (!result.IsSuccess)
				return BadRequest(result.Message);

			return Ok(result.Message);
		}

		#endregion
	}
}
