using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Food_Hub.Application.Models.Dto.Authentication
{
   
    public class SignUpDto
    {
        public string Name { get; set; }    // من UI
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }    // "Customer" or "Merchant"
    }


}
