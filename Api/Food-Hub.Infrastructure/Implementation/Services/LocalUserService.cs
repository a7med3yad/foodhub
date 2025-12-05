using Food_Hub.Application.Abstraction.Authentication;
using Food_Hub.Core.Entities;
using Food_Hub.Core.Interfaces.Repositories;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Food_Hub.Infrastructure.Implementation.Services
{

    public class LocalUserService : ILocalUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _unitOfWork;

        public LocalUserService(
            UserManager<ApplicationUser> userManager,
            IUnitOfWork unitOfWork)
        {
            _userManager = userManager;
            _unitOfWork = unitOfWork;
        }

        public async Task CreateUserAsync(string name, string email, string role)
        {
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                RoleType = role,    
                EmailConfirmed = false
            };

            var result = await _userManager.CreateAsync(user);

            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                throw new Exception("Failed to create local user: " + errors);
            }

            // Auto-create Customer or Restaurant profile based on role
            if (role == "Customer")
            {
                var customer = new Customer
                {
                    UserId = user.Id,
                    FirstName = name,
                    LastName = "",
                    Gender = "",
                    DateOfBirth = DateOnly.FromDateTime(DateTime.UtcNow), // Default value
                    IsDeleted = false
                };
                await _unitOfWork.CustomerRepository.CreateAsync(customer);
            }
            else if (role == "Merchant")
            {
                var restaurant = new Restaurant
                {
                    UserId = user.Id,
                    RestaurantName = name,
                    RestaurantDescription = "",
                    ImageUrl = null,
                    IsOpen = false,
                    CreatedAt = DateTime.UtcNow,
                    IsDeleted = false
                };
                await _unitOfWork.RestaurantRepository.CreateAsync(restaurant);
            }

            await _unitOfWork.saveAsync();
        }

        public async Task ConfirmUserAsync(string email, string cognitoSub)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null) return;

            user.EmailConfirmed = true;
            user.CognitoSub = cognitoSub;

            await _userManager.UpdateAsync(user);
            await _unitOfWork.saveAsync();
        }

        public async Task UpdateLastLoginAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null) return;


            await _userManager.UpdateAsync(user);
            await _unitOfWork.saveAsync();
        }
    }
}
