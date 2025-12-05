using System;

namespace Food_Hub.Application.Models.Input.Profile.Merchant
{
    public class MerchantAddAdressInput
    {
        public string UserId { get; set; }
        public string StreetAddress { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PostalCode { get; set; }
        public string Country { get; set; }
        public bool IsDefault { get; set; }
    }
}
