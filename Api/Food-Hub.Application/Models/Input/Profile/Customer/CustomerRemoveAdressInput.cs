using System;

namespace Food_Hub.Application.Models.Input.Profile.Customer
{
    public class CustomerRemoveAdressInput
    {
        public string UserId { get; set; }
        public int AddressId { get; set; }
    }
}
