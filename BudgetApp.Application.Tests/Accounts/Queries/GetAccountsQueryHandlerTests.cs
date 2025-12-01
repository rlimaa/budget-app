using BudgetApp.Application.Accounts.Queries.GetAccounts;
using BudgetApp.Application.Common.Interfaces;
using BudgetApp.Domain.Enums;
using BudgetApp.Domain.Models;
using FluentAssertions;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace BudgetApp.Application.Tests.Accounts.Queries
{
    public class GetAccountsQueryHandlerTests
    {
        private readonly Mock<IAccountRepository> _mockAccountRepository;
        private readonly Mock<ICurrentUserService> _mockCurrentUserService;
        private readonly GetAccountsQueryHandler _handler;
        private readonly Guid _userId = Guid.NewGuid();

        public GetAccountsQueryHandlerTests()
        {
            _mockAccountRepository = new Mock<IAccountRepository>();
            _mockCurrentUserService = new Mock<ICurrentUserService>();

            _mockCurrentUserService.Setup(x => x.UserId).Returns(_userId);
            _mockCurrentUserService.Setup(x => x.IsAuthenticated).Returns(true);

            _handler = new GetAccountsQueryHandler(
                _mockAccountRepository.Object,
                _mockCurrentUserService.Object);
        }

        [Fact]
        public async Task Handle_ReturnsAllUserAccounts()
        {
            // Arrange
            var query = new GetAccountsQuery();

            var accounts = new List<Account>
            {
                CreateTestAccount("Checking", AccountType.Checking, 1000),
                CreateTestAccount("Savings", AccountType.Savings, 5000),
                CreateTestAccount("Investment", AccountType.Investment, 10000)
            };

            _mockAccountRepository
                .Setup(repo => repo.GetByUserIdAsync(_userId))
                .ReturnsAsync(accounts);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(3);

            result.Should().Contain(x => x.Name == "Checking" && x.Type == AccountType.Checking && x.CurrentBalance == 1000);
            result.Should().Contain(x => x.Name == "Savings" && x.Type == AccountType.Savings && x.CurrentBalance == 5000);
            result.Should().Contain(x => x.Name == "Investment" && x.Type == AccountType.Investment && x.CurrentBalance == 10000);
        }

        [Fact]
        public async Task Handle_WhenUserNotAuthenticated_ThrowsUnauthorizedAccessException()
        {
            // Arrange
            var query = new GetAccountsQuery();

            _mockCurrentUserService.Setup(x => x.UserId).Returns((Guid?)null);
            _mockCurrentUserService.Setup(x => x.IsAuthenticated).Returns(false);

            // Act & Assert
            Func<Task> act = async () => await _handler.Handle(query, CancellationToken.None);

            await act.Should().ThrowAsync<UnauthorizedAccessException>()
                .WithMessage("User is not authenticated.");

            _mockAccountRepository.Verify(repo => repo.GetByUserIdAsync(It.IsAny<Guid>()), Times.Never);
        }

        private Account CreateTestAccount(string name, AccountType type, decimal balance)
        {
            return Account.Create(_userId, name, type, balance);
        }
    }
}
