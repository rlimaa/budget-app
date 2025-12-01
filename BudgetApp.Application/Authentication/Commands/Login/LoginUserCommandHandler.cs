using BudgetApp.Application.Authentication.Commands.Login;
using BudgetApp.Application.Common.Interfaces;
using BudgetApp.Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace BudgetApp.Application.Authentication.Commands.Login
{
    public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, LoginUserResult>
    {
        private readonly UserManager<User> _userManager;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly ILogger<LoginUserCommandHandler> _logger;

        public LoginUserCommandHandler(
            UserManager<User> userManager,
            IJwtTokenGenerator jwtTokenGenerator,
            ILogger<LoginUserCommandHandler> logger)
        {
            _userManager = userManager;
            _jwtTokenGenerator = jwtTokenGenerator;
            _logger = logger;
        }

        public async Task<LoginUserResult> Handle(LoginUserCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // Find user by email
                var user = await _userManager.FindByEmailAsync(request.Email);

                if (user == null)
                {
                    _logger.LogWarning("Login failed: User with email {Email} not found", request.Email);
                    return new LoginUserResult
                    {
                        Success = false,
                        Error = "Invalid email or password"
                    };
                }

                // Check password
                bool isPasswordValid = await _userManager.CheckPasswordAsync(user, request.Password);

                if (!isPasswordValid)
                {
                    _logger.LogWarning("Login failed: Invalid password for user {Email}", request.Email);
                    return new LoginUserResult
                    {
                        Success = false,
                        Error = "Invalid email or password"
                    };
                }

                // Generate JWT token
                string token = _jwtTokenGenerator.GenerateToken(user);

                _logger.LogInformation("User {Email} logged in successfully", request.Email);

                return new LoginUserResult
                {
                    Success = true,
                    UserId = user.Id,
                    Email = user.Email, // Now directly using the string Email property
                    Name = user.Name,
                    Token = token
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login for user {Email}", request.Email);
                return new LoginUserResult
                {
                    Success = false,
                    Error = "An error occurred during login. Please try again."
                };
            }
        }
    }
}
