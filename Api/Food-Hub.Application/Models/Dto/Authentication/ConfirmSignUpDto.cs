using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Food_Hub.Application.Models.Dto.Authentication
{
    public class ConfirmSignUpDto
    {
        public string Email { get; set; }
        public string Code { get; set; }
    }

   
}
