using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace Food_Hub.Core.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string CognitoSub { get; set; }

        public string RoleType { get; set; }
        public virtual Customer Customer { get; set; }
        public virtual Restaurant Restaurant { get; set; }
        public virtual UserPhoto UserPhoto { get; set; }

        public virtual ICollection<Address> Addresses { get; set; } = new List<Address>();
        public virtual ICollection<Order> CustomerOrders { get; set; } = new List<Order>();
        public virtual ICollection<Order> MerchantOrders { get; set; } = new List<Order>();
    }
}
