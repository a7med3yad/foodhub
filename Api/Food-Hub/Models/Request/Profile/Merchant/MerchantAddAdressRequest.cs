namespace Food_Hub.Models.Request.Profile.Merchant
{
    public class MerchantAddAdressRequest
    {
        public string StreetAddress { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PostalCode { get; set; }
        public string Country { get; set; }
        public bool IsDefault { get; set; }
    }
}
