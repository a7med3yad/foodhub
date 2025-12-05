using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Food_Hub.Application.Models.Dto.Authentication
{
    public class LoginDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
