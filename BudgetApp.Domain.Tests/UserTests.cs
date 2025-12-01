using BudgetApp.Domain.Models;
using BudgetApp.Domain.Enums;
using BudgetApp.Domain.ValueObjects;
using FluentAssertions;
using Moq;
using System;
using Xunit;

namespace BudgetApp.Domain.Tests
{
    public class UserTests
    {
        [Fact]
        public void Create_WithValidInputs_CreatesUserSuccessfully()
        {
            // Arrange
            string email = "test@example.com";
            string name = "John Doe";
            string currency = "EUR";
            UserRole role = UserRole.User;

            // Act
            var user = User.Create(email, name, currency, role);

            // Assert
            user.Should().NotBeNull();
            user.Id.Should().NotBe(Guid.Empty);
            user.Email.Should().Be(new Email(email.ToLowerInvariant()));
            user.Name.Should().Be(name);
            user.PrimaryCurrency.Should().Be(currency);
            user.Role.Should().Be(role);
        }

        [Fact]
        public void Create_WithDefaultValues_SetsDefaultCurrencyAndRole()
        {
            // Arrange
            string email = "test@example.com";
            string passwordHash = "hashedPassword123";
            string name = "John Doe";

            // Act
            var user = User.Create(email, passwordHash, name);

            // Assert
            user.PrimaryCurrency.Should().Be("USD");
            user.Role.Should().Be(UserRole.User);
        }

        [Theory]
        [InlineData("invalid-email")]
        [InlineData("invalid@")]
        [InlineData("@example.com")]
        [InlineData("test@example")]
        [InlineData("")]
        [InlineData(null)]
        public void Create_WithInvalidEmail_ThrowsArgumentException(string invalidEmail)
        {
            // Arrange
            string passwordHash = "hashedPassword123";
            string name = "John Doe";

            // Act & Assert
            Action act = () => User.Create(invalidEmail, passwordHash, name);
            act.Should().Throw<ArgumentException>()
               .Where(e => e.Message.Contains("email", StringComparison.OrdinalIgnoreCase) ||
                           e.ParamName == "email");
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public void Create_WithEmptyPasswordHash_ThrowsArgumentException(string invalidPasswordHash)
        {
            // Arrange
            string email = "test@example.com";
            string name = "John Doe";

            // Act & Assert
            Action act = () => User.Create(email, invalidPasswordHash, name);
            act.Should().Throw<ArgumentException>()
               .Where(e => e.ParamName == "passwordHash");
        }

        [Fact]
        public void Email_WithValidEmail_CreatesEmailSuccessfully()
        {
            // Arrange
            string validEmail = "test@example.com";

            // Act
            var email = new Email(validEmail);

            // Assert
            email.Value.Should().Be(validEmail.ToLowerInvariant());

            // Test User email functionality
            var user = User.Create(validEmail, "password", "name");
            user.GetEmailValueObject().Value.Should().Be(validEmail.ToLowerInvariant());
        }

        [Theory]
        [InlineData("invalid-email")]
        [InlineData("invalid@")]
        [InlineData("@example.com")]
        [InlineData("test@example")]
        public void Email_WithInvalidEmail_ThrowsArgumentException(string invalidEmail)
        {
            // Act & Assert
            Action act = () => new Email(invalidEmail);
            act.Should().Throw<ArgumentException>()
               .Where(e => e.Message.Contains("Invalid email format", StringComparison.OrdinalIgnoreCase));
        }

        [Fact]
        public void VerifyPassword_WithCorrectPassword_ReturnsTrue()
        {
            // Arrange
            string password = "password123";
            string passwordHash = "hashedPassword123";

            var userManagerMock = new Mock<IUserManager>();
            userManagerMock.Setup(m => m.VerifyPassword(passwordHash, password))
                .Returns(true);

            var user = User.Create("test@example.com", passwordHash, "John Doe");

            // Act
            bool result = user.VerifyPassword(password, userManagerMock.Object);

            // Assert
            result.Should().BeTrue();
            userManagerMock.Verify(m => m.VerifyPassword(passwordHash, password), Times.Once);
        }

        [Fact]
        public void VerifyPassword_WithIncorrectPassword_ReturnsFalse()
        {
            // Arrange
            string passwordHash = "correctPasswordHash";
            string wrongPassword = "wrongPassword";

            var userManagerMock = new Mock<IUserManager>();
            userManagerMock.Setup(m => m.VerifyPassword(passwordHash, wrongPassword))
                .Returns(false);

            var user = User.Create("test@example.com", passwordHash, "John Doe");

            // Act
            bool result = user.VerifyPassword(wrongPassword, userManagerMock.Object);

            // Assert
            result.Should().BeFalse();
            userManagerMock.Verify(m => m.VerifyPassword(passwordHash, wrongPassword), Times.Once);
        }
    }
}
