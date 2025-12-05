using Food_Hub.Core.Entities;
using Food_Hub.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Food_Hub.Application.Models.Dto.Profile.Merchant
{
	public class MerchantProfileDto
	{
		public string UserId { get; set; }
		public string Email { get; set; }
		public string PhoneNumber { get; set; }
		public string ProfilePhotoUrl { get; set; }
		public string RestaurantName { get; set; }
		public string RestaurantDescription { get; set; }
		public string RestaurantImageUrl { get; set; }
		public bool IsOpen { get; set; }
		public DateTime CreatedAt { get; set; }
		public List<MerchantAddressDto> Addresses { get; set; } = new List<MerchantAddressDto>();
	}

	public class MerchantAddressDto
	{
		public int AddressId { get; set; }
		public string StreetAddress { get; set; }
		public string City { get; set; }
		public string State { get; set; }
		public string ZipCode { get; set; }
		public string Country { get; set; }
		public bool IsDefault { get; set; }
	}
}
