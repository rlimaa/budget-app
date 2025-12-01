using BudgetApp.Application.Users.Commands.RegisterUser;
using BudgetApp.Domain.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Moq;
using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Xunit;

namespace BudgetApp.Application.Tests.Users.Commands
{
    public class RegisterUserCommandHandlerTests
    {
        private readonly Mock<FakeUserManager> _userManagerMock;
        private readonly Mock<IPasswordHasher<User>> _passwordHasherMock;
        private readonly RegisterUserCommandHandler _handler;

        public RegisterUserCommandHandlerTests()
        {
            _userManagerMock = new Mock<FakeUserManager>();
            _passwordHasherMock = new Mock<IPasswordHasher<User>>();
            _handler = new RegisterUserCommandHandler(
                _userManagerMock.Object,
                _passwordHasherMock.Object);
        }

        [Fact]
        public async Task Handle_WhenEmailIsUnique_ShouldCreateUserSuccessfully()
        {
            // Arrange
            var command = new RegisterUserCommand
            {
                Email = "test@example.com",
                Password = "Password123!",
                Name = "Test User"
            };

            _userManagerMock.Setup(x => x.FindByEmailAsync(command.Email))
                .ReturnsAsync((User)null);

            string hashedPassword = "hashedPassword123";
            _passwordHasherMock.Setup(x => x.HashPassword(It.IsAny<User>(), command.Password))
                .Returns(hashedPassword);

            _userManagerMock.Setup(x => x.CreateAsync(It.IsAny<User>()))
                .ReturnsAsync(IdentityResult.Success);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Success.Should().BeTrue();
            result.UserId.Should().NotBeEmpty();
            result.Error.Should().BeNull();

            _userManagerMock.Verify(x => x.FindByEmailAsync(command.Email), Times.Once);
            _passwordHasherMock.Verify(x => x.HashPassword(It.IsAny<User>(), command.Password), Times.Once);
            _userManagerMock.Verify(x => x.CreateAsync(It.IsAny<User>()), Times.Once);
        }

        [Fact]
        public async Task Handle_WhenEmailExists_ShouldReturnError()
        {
            // Arrange
            var command = new RegisterUserCommand
            {
                Email = "existing@example.com",
                Password = "Password123!",
                Name = "Test User"
            };

            var existingUser = User.Create(command.Email, "existingHash", "Existing User");
            _userManagerMock.Setup(x => x.FindByEmailAsync(command.Email))
                .ReturnsAsync(existingUser);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error.Should().Contain("already in use");

            _userManagerMock.Verify(x => x.FindByEmailAsync(command.Email), Times.Once);
            _userManagerMock.Verify(x => x.CreateAsync(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task Handle_WhenUserManagerFails_ShouldReturnErrors()
        {
            // Arrange
            var command = new RegisterUserCommand
            {
                Email = "test@example.com",
                Password = "Password123!",
                Name = "Test User"
            };

            _userManagerMock.Setup(x => x.FindByEmailAsync(command.Email))
                .ReturnsAsync((User)null);

            _passwordHasherMock.Setup(x => x.HashPassword(It.IsAny<User>(), command.Password))
                .Returns("hashedPassword");

            var identityErrors = new[]
            {
                new IdentityError { Description = "Error 1" },
                new IdentityError { Description = "Error 2" }
            };

            _userManagerMock.Setup(x => x.CreateAsync(It.IsAny<User>()))
                .ReturnsAsync(IdentityResult.Failed(identityErrors));

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error.Should().Contain("Error 1");
            result.Error.Should().Contain("Error 2");

            _userManagerMock.Verify(x => x.FindByEmailAsync(command.Email), Times.Once);
            _userManagerMock.Verify(x => x.CreateAsync(It.IsAny<User>()), Times.Once);
        }
    }

    // Fake UserManager since it's sealed and can't be directly mocked
    public class FakeUserManager : UserManager<User>
    {
        public FakeUserManager()
            : base(
                  new Mock<IUserStore<User>>().Object,
                  new Mock<IOptions<IdentityOptions>>().Object,
                  new Mock<IPasswordHasher<User>>().Object,
                  Array.Empty<IUserValidator<User>>(),
                  Array.Empty<IPasswordValidator<User>>(),
                  new Mock<ILookupNormalizer>().Object,
                  new Mock<IdentityErrorDescriber>().Object,
                  new Mock<IServiceProvider>().Object,
                  new Mock<ILogger<UserManager<User>>>().Object)
        { }
    }
}
