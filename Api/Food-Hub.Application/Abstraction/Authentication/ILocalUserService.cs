using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Food_Hub.Application.Abstraction.Authentication
{
    public interface ILocalUserService
    {
        Task CreateUserAsync(string name, string email, string role);
        Task ConfirmUserAsync(string email, string cognitoSub);
        Task UpdateLastLoginAsync(string email);
    }
}
