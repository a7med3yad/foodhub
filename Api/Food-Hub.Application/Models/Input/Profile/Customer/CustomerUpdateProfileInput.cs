using System;

namespace Food_Hub.Application.Models.Input.Profile.Customer
{
	public class CustomerUpdateProfileInput
	{
		public string UserId { get; set; }
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public string Gender { get; set; }
		public DateOnly? DateOfBirth { get; set; }
		public string PhoneNumber { get; set; }
	}
}
