using Food_Hub.Models.Request.Profile.Customer;
using Food_Hub.Application.Abstraction.Profile.CustomerProfile;
using Food_Hub.Application.Models.Input.Profile.Customer;
using Food_Hub.Core.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Food_Hub.Controllers
{
	/// <summary>
	/// Provides profile management operations for customers such as 
	/// retrieving profile information, managing addresses, updating profile, and uploading photos.
	/// </summary>
	/// <remarks>
	/// All endpoints require Bearer authentication with the <c>Customer</c> role from Cognito.
	/// </remarks>
	[Route("api/[controller]")]
	[ApiController]
	[Authorize(Policy = "CustomerOnly")]
	public class CustomerProfileController : ControllerBase
	{
		private readonly ICustomerProfileService _service;

		public CustomerProfileController(ICustomerProfileService service)
		{
			_service = service;
		}

		#region Get Profile

		/// <summary>
		/// Retrieves the profile details of the authenticated customer.
		/// </summary>
		/// <returns>Customer profile data.</returns>
		/// <response code="200">Profile retrieved successfully.</response>
		/// <response code="400">Failed to retrieve profile.</response>
		[HttpGet("get-customer-profile")]
		public async Task<IActionResult> Get()
		{
			// Get userId from Cognito "sub" claim
			var userId = User.FindFirst("sub")?.Value;
			if (string.IsNullOrEmpty(userId))
				return Unauthorized("User ID not found in token");

			var result = await _service.GetCustomerProfile(new CustomerGetCustomerProfileInput
			{
				UserId = userId
			});

			if (!result.IsSuccess)
				return BadRequest(result.Message);

			return Ok(result.Data);
		}

		#endregion

		#region Update Profile

		/// <summary>
		/// Updates customer profile information (name, phone, date of birth, etc.)
		/// </summary>
		/// <param name="request">Profile update data</param>
		/// <returns>Status message.</returns>
		/// <response code="200">Profile updated successfully.</response>
		/// <response code="400">Failed to update profile.</response>
		[HttpPut("update-profile")]
		public async Task<IActionResult> UpdateProfile([FromBody] CustomerUpdateProfileInput request)
		{
			var userId = User.FindFirst("sub")?.Value;
			if (string.IsNullOrEmpty(userId))
				return Unauthorized("User ID not found in token");

			request.UserId = userId; // Override to ensure security

			var result = await _service.UpdateCustomerProfile(request);

			if (!result.IsSuccess)
				return BadRequest(result.Message);

			return Ok(result.Message);
		}

		#endregion

		#region Upload Profile Photo

		/// <summary>
		/// Uploads a profile photo for the customer (to S3)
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

			var result = await _service.UpdateCustomerPhoto(userId, file);

			if (!result.IsSuccess)
				return BadRequest(result.Message);

			return Ok(new { photoUrl = result.Data, message = result.Message });
		}

		#endregion

		#region Add Address

		/// <summary>
		/// Adds a new address to the customer's profile.
		/// </summary>
		/// <param name="request">Address details to add.</param>
		/// <returns>Status message.</returns>
		/// <response code="200">Address added successfully.</response>
		/// <response code="400">Failed to add address.</response>
		[HttpPost("add-adress")]
		public async Task<IActionResult> Post([FromBody] CustomerAddAdressRequest request)
		{
			var userId = User.FindFirst("sub")?.Value;
			if (string.IsNullOrEmpty(userId))
				return Unauthorized("User ID not found in token");

			var result = await _service.AddAdress(new CustomerAddAdressInput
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
		/// Deletes an address from the customer's profile.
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

			var result = await _service.RemoveAdress(new CustomerRemoveAdressInput
			{
				UserId = userId,
				AddressId = id
			});

			if (!result.IsSuccess)
				return BadRequest(result.Message);

			return Ok(result.Message);
		}

		#endregion

		#region Set Default Address

		/// <summary>
		/// Sets an address as the default address for the customer.
		/// </summary>
		/// <param name="id">ID of the address to set as default.</param>
		/// <returns>Status message.</returns>
		/// <response code="200">Default address set successfully.</response>
		/// <response code="400">Failed to set default address.</response>
		[HttpPut("set-adress-default/{id}")]
		public async Task<IActionResult> Put(int id)
		{
			var userId = User.FindFirst("sub")?.Value;
			if (string.IsNullOrEmpty(userId))
				return Unauthorized("User ID not found in token");

			var result = await _service.MakeAdressDefault(new CustomerMakeAdressDefaultInput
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
