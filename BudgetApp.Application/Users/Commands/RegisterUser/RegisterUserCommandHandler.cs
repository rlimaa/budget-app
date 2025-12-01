using BudgetApp.Domain.Models;
using BudgetApp.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace BudgetApp.Application.Users.Commands.RegisterUser
{
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, RegisterUserResult>
    {
        private readonly UserManager<User> _userManager;
        private readonly IPasswordHasher<User> _passwordHasher;

        public RegisterUserCommandHandler(
            UserManager<User> userManager,
            IPasswordHasher<User> passwordHasher)
        {
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
            _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
        }

        public async Task<RegisterUserResult> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            // Check if email is already in use
            var existingUser = await _userManager.FindByEmailAsync(request.Email);
            if (existingUser != null)
            {
                return new RegisterUserResult
                {
                    Success = false,
                    Error = "Email is already in use."
                };
            }

            try
            {
                // Create user without password hash initially
                var user = User.Create(
                    request.Email,
                    "placeholder", // Temporary placeholder for password hash
                    request.Name
                );

                // Hash password with ASP.NET Identity password hasher
                user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

                // Save user using UserManager
                var result = await _userManager.CreateAsync(user);

                if (result.Succeeded)
                {
                    return new RegisterUserResult
                    {
                        Success = true,
                        UserId = user.Id.ToString()
                    };
                }
                else
                {
                    return new RegisterUserResult
                    {
                        Success = false,
                        Error = string.Join(", ", result.Errors.Select(e => e.Description))
                    };
                }
            }
            catch (Exception ex)
            {
                return new RegisterUserResult
                {
                    Success = false,
                    Error = $"Registration failed: {ex.Message}"
                };
            }
        }
    }
}
