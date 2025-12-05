using Food_Hub.Application.Models.Dto.Profile.Merchant;
using System;
using System.Collections.Generic;
using System.Text;

namespace Food_Hub.Application.Models.Dto.Profile.Customer
{
	public class CustomerProfileDto
	{
		public string UserId { get; set; }
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public string Gender { get; set; }
		public DateOnly DateOfBirth { get; set; }
		public string Email { get; set; }
		public string PhoneNumber { get; set; }
		public string ProfilePhotoUrl { get; set; }
		public List<CustomerAddressDto> Addresses { get; set; } = new List<CustomerAddressDto>();
	}

	public class CustomerAddressDto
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
