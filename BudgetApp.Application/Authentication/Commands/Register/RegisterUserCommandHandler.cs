using BudgetApp.Application.Authentication.Commands.Register;
using BudgetApp.Application.Common.Interfaces;
using BudgetApp.Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace BudgetApp.Application.Authentication.Commands.Register
{
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, RegisterUserResult>
    {
        private readonly UserManager<User> _userManager;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly ILogger<RegisterUserCommandHandler> _logger;

        public RegisterUserCommandHandler(
            UserManager<User> userManager,
            IJwtTokenGenerator jwtTokenGenerator,
            ILogger<RegisterUserCommandHandler> logger)
        {
            _userManager = userManager;
            _jwtTokenGenerator = jwtTokenGenerator;
            _logger = logger;
        }

        public async Task<RegisterUserResult> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // Check if user already exists
                var existingUser = await _userManager.FindByEmailAsync(request.Email);
                if (existingUser != null)
                {
                    _logger.LogWarning("Registration failed: Email {Email} already exists", request.Email);
                    return new RegisterUserResult
                    {
                        Success = false,
                        Error = "A user with this email already exists"
                    };
                }

                // Create new user with the factory method - no password here
                var user = User.Create(
                    request.Email,
                    request.Name,
                    request.PrimaryCurrency
                );

                // Create the user with Identity, which will handle password hashing
                var result = await _userManager.CreateAsync(user, request.Password);

                if (!result.Succeeded)
                {
                    _logger.LogWarning("Registration failed for {Email}: {Errors}",
                        request.Email, string.Join(", ", result.Errors));

                    return new RegisterUserResult
                    {
                        Success = false,
                        Error = string.Join(", ", result.Errors)
                    };
                }

                _logger.LogInformation("User {Email} registered successfully", request.Email);

                return new RegisterUserResult
                {
                    Success = true,
                    UserId = user.Id
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during user registration for {Email}", request.Email);
                return new RegisterUserResult
                {
                    Success = false,
                    Error = "An error occurred during registration. Please try again."
                };
            }
        }
    }
}
