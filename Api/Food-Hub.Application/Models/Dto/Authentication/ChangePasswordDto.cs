using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Food_Hub.Application.Models.Dto.Authentication
{
    
    public class ChangePasswordDto
    {
        public string AccessToken { get; set; } // ممكن تاخده من الـ frontend من localStorage
        public string OldPassword { get; set; }
        public string NewPassword { get; set; }
    }
}
