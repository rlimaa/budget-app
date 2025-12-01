using BudgetApp.Domain.Models;
using BudgetApp.Domain.Enums;
using BudgetApp.Domain.ValueObjects;
using FluentAssertions;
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
            string passwordHash = "hashedPassword123";
            string name = "John Doe";
            string currency = "EUR";
            UserRole role = UserRole.User;

            // Act
            var user = User.Create(email, passwordHash, name, currency, role);

            // Assert
            user.Should().NotBeNull();
            user.Id.Should().NotBe(Guid.Empty);
            user.Email.Value.Should().Be(email.ToLowerInvariant());
            user.PasswordHash.Should().Be(passwordHash);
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
            var user = User.Create("test@example.com", password, "John Doe");

            // Act
            bool result = user.VerifyPassword(password);

            // Assert
            result.Should().BeTrue();
        }

        [Fact]
        public void VerifyPassword_WithIncorrectPassword_ReturnsFalse()
        {
            // Arrange
            var user = User.Create("test@example.com", "correctPassword", "John Doe");

            // Act
            bool result = user.VerifyPassword("wrongPassword");

            // Assert
            result.Should().BeFalse();
        }
    }
}
