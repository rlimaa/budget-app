using BudgetApp.Application.Accounts.Commands.CreateAccount;
using BudgetApp.Application.Common.Interfaces;
using BudgetApp.Domain.Enums;
using BudgetApp.Domain.Models;
using FluentAssertions;
using Moq;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace BudgetApp.Application.Tests.Accounts.Commands
{
    public class CreateAccountCommandHandlerTests
    {
        private readonly Mock<IAccountRepository> _mockAccountRepository;
        private readonly Mock<ICurrentUserService> _mockCurrentUserService;
        private readonly CreateAccountCommandHandler _handler;
        private readonly Guid _userId = Guid.NewGuid();

        public CreateAccountCommandHandlerTests()
        {
            _mockAccountRepository = new Mock<IAccountRepository>();
            _mockCurrentUserService = new Mock<ICurrentUserService>();

            _mockCurrentUserService.Setup(x => x.UserId).Returns(_userId);
            _mockCurrentUserService.Setup(x => x.IsAuthenticated).Returns(true);

            _handler = new CreateAccountCommandHandler(
                _mockAccountRepository.Object,
                _mockCurrentUserService.Object);
        }

        [Fact]
        public async Task Handle_WithValidCommand_CreatesAccount()
        {
            // Arrange
            var command = new CreateAccountCommand
            {
                Name = "Test Account",
                Type = AccountType.Savings,
                InitialBalance = 500
            };

            Account? capturedAccount = null;

            _mockAccountRepository
                .Setup(repo => repo.CreateAsync(It.IsAny<Account>()))
                .Callback<Account>(account =>
                {
                    capturedAccount = account;
                })
                .ReturnsAsync((Account account) => account);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            _mockAccountRepository.Verify(repo => repo.CreateAsync(It.IsAny<Account>()), Times.Once);

            capturedAccount.Should().NotBeNull();
            capturedAccount!.Name.Should().Be(command.Name);
            capturedAccount!.Type.Should().Be(command.Type);
            capturedAccount!.InitialBalance.Should().Be(command.InitialBalance);
            capturedAccount!.UserId.Should().Be(_userId);

            result.Should().NotBeNull();
            result.Name.Should().Be(command.Name);
            result.Type.Should().Be(command.Type);
            result.InitialBalance.Should().Be(command.InitialBalance);
            result.CurrentBalance.Should().Be(command.InitialBalance);
        }

        [Fact]
        public async Task Handle_WhenUserNotAuthenticated_ThrowsUnauthorizedAccessException()
        {
            // Arrange
            var command = new CreateAccountCommand
            {
                Name = "Test Account",
                Type = AccountType.Savings,
                InitialBalance = 500
            };

            _mockCurrentUserService.Setup(x => x.UserId).Returns((Guid?)null);
            _mockCurrentUserService.Setup(x => x.IsAuthenticated).Returns(false);

            // Act & Assert
            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

            await act.Should().ThrowAsync<UnauthorizedAccessException>()
                .WithMessage("User is not authenticated.");

            _mockAccountRepository.Verify(repo => repo.CreateAsync(It.IsAny<Account>()), Times.Never);
        }
    }
}
