using System;

namespace Food_Hub.Application.Models.Input.Profile.Merchant
{
	public class MerchantUpdateRestaurantInput
	{
		public string UserId { get; set; }
		public string RestaurantName { get; set; }
		public string RestaurantDescription { get; set; }
		public bool? IsOpen { get; set; }
	}
}
