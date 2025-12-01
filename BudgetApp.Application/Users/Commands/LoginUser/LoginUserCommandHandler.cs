using BudgetApp.Application.Common.Interfaces;
using BudgetApp.Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System.Threading;
using System.Threading.Tasks;

namespace BudgetApp.Application.Users.Commands.LoginUser
{
    public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, LoginUserResult>
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public LoginUserCommandHandler(
            UserManager<User> userManager,
            SignInManager<User> signInManager,
            IJwtTokenGenerator jwtTokenGenerator)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<LoginUserResult> Handle(LoginUserCommand request, CancellationToken cancellationToken)
        {
            // Find the user by email
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
            {
                return new LoginUserResult
                {
                    Success = false,
                    Error = "Invalid email or password."
                };
            }

            // Check if password is correct
            var signInResult = await _signInManager.CheckPasswordSignInAsync(user, request.Password, false);
            if (!signInResult.Succeeded)
            {
                return new LoginUserResult
                {
                    Success = false,
                    Error = "Invalid email or password."
                };
            }

            // Generate JWT token
            var (token, expiration) = _jwtTokenGenerator.GenerateToken(user);

            // Return successful result with token
            return new LoginUserResult
            {
                Success = true,
                Token = token,
                Expires = expiration
            };
        }
    }
}
