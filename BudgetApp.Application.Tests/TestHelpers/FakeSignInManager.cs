using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using System;
using System.Threading.Tasks;

namespace BudgetApp.Application.Tests.TestHelpers
{
    public class FakeSignInManager<TUser> : SignInManager<TUser> where TUser : class
    {
        private readonly Func<TUser, string, bool> _passwordValidator;

        public FakeSignInManager(
            UserManager<TUser> userManager,
            Func<TUser, string, bool> passwordValidator = null)
            : base(
                userManager,
                new Mock<IHttpContextAccessor>().Object,
                new Mock<IUserClaimsPrincipalFactory<TUser>>().Object,
                new Mock<IOptions<IdentityOptions>>().Object,
                new Mock<ILogger<SignInManager<TUser>>>().Object,
                new Mock<IAuthenticationSchemeProvider>().Object,
                new Mock<IUserConfirmation<TUser>>().Object)
        {
            _passwordValidator = passwordValidator ?? ((_, __) => true);
        }

        public override Task<SignInResult> CheckPasswordSignInAsync(TUser user, string password, bool lockoutOnFailure)
        {
            var isValid = _passwordValidator(user, password);
            return Task.FromResult(isValid ? SignInResult.Success : SignInResult.Failed);
        }
    }
}
