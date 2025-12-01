using BudgetApp.Domain.Enums;
using BudgetApp.Domain.Models;
using FluentAssertions;
using System;
using Xunit;

namespace BudgetApp.Domain.Tests.Models
{
    public class AccountTests
    {
        [Fact]
        public void Create_WithValidParams_ReturnsAccount()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var name = "Checking Account";
            var type = AccountType.Checking;
            var initialBalance = 1000m;

            // Act
            var account = Account.Create(userId, name, type, initialBalance);

            // Assert
            account.Should().NotBeNull();
            account.Id.Should().NotBe(Guid.Empty);
            account.UserId.Should().Be(userId);
            account.Name.Should().Be(name);
            account.Type.Should().Be(type);
            account.InitialBalance.Should().Be(initialBalance);
            account.CurrentBalance.Should().Be(initialBalance);
            account.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        }

        [Fact]
        public void Create_WithEmptyUserId_ThrowsArgumentException()
        {
            // Arrange
            var userId = Guid.Empty;
            var name = "Checking Account";
            var type = AccountType.Checking;
            var initialBalance = 1000m;

            // Act & Assert
            Action act = () => Account.Create(userId, name, type, initialBalance);

            act.Should().Throw<ArgumentException>()
                .WithMessage("*User ID cannot be empty*")
                .And.ParamName.Should().Be("userId");
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public void Create_WithInvalidName_ThrowsArgumentException(string name)
        {
            // Arrange
            var userId = Guid.NewGuid();
            var type = AccountType.Checking;
            var initialBalance = 1000m;

            // Act & Assert
            Action act = () => Account.Create(userId, name, type, initialBalance);

            act.Should().Throw<ArgumentException>()
                .WithMessage("*Account name cannot be empty*")
                .And.ParamName.Should().Be("name");
        }

        [Fact]
        public void Create_WithNegativeInitialBalance_ThrowsArgumentException()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var name = "Checking Account";
            var type = AccountType.Checking;
            var initialBalance = -100m;

            // Act & Assert
            Action act = () => Account.Create(userId, name, type, initialBalance);

            act.Should().Throw<ArgumentException>()
                .WithMessage("*Initial balance cannot be negative*")
                .And.ParamName.Should().Be("initialBalance");
        }

        [Fact]
        public void UpdateBalance_SetsNewCurrentBalance()
        {
            // Arrange
            var account = Account.Create(
                Guid.NewGuid(),
                "Savings Account",
                AccountType.Savings,
                500m);

            var newBalance = 750m;

            // Act
            account.UpdateBalance(newBalance);

            // Assert
            account.CurrentBalance.Should().Be(newBalance);
            account.InitialBalance.Should().Be(500m); // Initial balance should remain unchanged
        }
    }
}
