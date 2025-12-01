using BudgetApp.Application.Common.Interfaces;
using BudgetApp.Application.Users.Commands.LoginUser;
using BudgetApp.Domain.Enums;
using BudgetApp.Domain.Models;
using BudgetApp.Domain.ValueObjects;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Moq;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace BudgetApp.Application.Tests.Users.Commands
{
    public class LoginUserCommandHandlerTests
    {
        private readonly Mock<UserManager<User>> _mockUserManager;
        private readonly Mock<SignInManager<User>> _mockSignInManager;
        private readonly Mock<IJwtTokenGenerator> _mockJwtTokenGenerator;
        private readonly LoginUserCommandHandler _handler;
        private readonly User _testUser;

        public LoginUserCommandHandlerTests()
        {
            // Mock UserManager
            var userStoreMock = new Mock<IUserStore<User>>();
            _mockUserManager = new Mock<UserManager<User>>(
                userStoreMock.Object, null, null, null, null, null, null, null, null);

            // Mock SignInManager
            _mockSignInManager = new Mock<SignInManager<User>>(
                _mockUserManager.Object,
                Mock.Of<Microsoft.AspNetCore.Http.IHttpContextAccessor>(),
                Mock.Of<IUserClaimsPrincipalFactory<User>>(),
                null, null, null, null);

            // Mock JWT Token Generator
            _mockJwtTokenGenerator = new Mock<IJwtTokenGenerator>();

            // Create the handler with mocks
            _handler = new LoginUserCommandHandler(
                _mockUserManager.Object,
                _mockSignInManager.Object,
                _mockJwtTokenGenerator.Object);

            // Create a test user
            _testUser = User.Create(
                "test@example.com",
                "hashedpassword123",
                "Test User",
                "USD",
                UserRole.User);

            // Setup token generation
            var expirationTime = DateTime.UtcNow.AddHours(1);
            _mockJwtTokenGenerator
                .Setup(g => g.GenerateToken(It.IsAny<User>()))
                .Returns(("test.jwt.token", expirationTime));
        }

        [Fact]
        public async Task Handle_WhenCredentialsAreValid_ReturnsSuccessWithToken()
        {
            // Arrange
            var command = new LoginUserCommand
            {
                Email = "test@example.com",
                Password = "Password123!"
            };

            _mockUserManager
                .Setup(m => m.FindByEmailAsync(command.Email))
                .ReturnsAsync(_testUser);

            _mockSignInManager
                .Setup(m => m.CheckPasswordSignInAsync(_testUser, command.Password, false))
                .ReturnsAsync(SignInResult.Success);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Success.Should().BeTrue();
            result.Token.Should().Be("test.jwt.token");
            result.Expires.Should().NotBeNull();
            result.Error.Should().BeNull();
        }

        [Fact]
        public async Task Handle_WhenUserDoesNotExist_ReturnsFailure()
        {
            // Arrange
            var command = new LoginUserCommand
            {
                Email = "nonexistent@example.com",
                Password = "Password123!"
            };

            _mockUserManager
                .Setup(m => m.FindByEmailAsync(command.Email))
                .ReturnsAsync((User)null);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Token.Should().BeNull();
            result.Expires.Should().BeNull();
            result.Error.Should().Be("Invalid email or password.");
        }

        [Fact]
        public async Task Handle_WhenPasswordIsIncorrect_ReturnsFailure()
        {
            // Arrange
            var command = new LoginUserCommand
            {
                Email = "test@example.com",
                Password = "WrongPassword!"
            };

            _mockUserManager
                .Setup(m => m.FindByEmailAsync(command.Email))
                .ReturnsAsync(_testUser);

            _mockSignInManager
                .Setup(m => m.CheckPasswordSignInAsync(_testUser, command.Password, false))
                .ReturnsAsync(SignInResult.Failed);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Token.Should().BeNull();
            result.Expires.Should().BeNull();
            result.Error.Should().Be("Invalid email or password.");
        }
    }
}
