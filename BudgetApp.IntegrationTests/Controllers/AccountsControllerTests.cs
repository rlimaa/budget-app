using BudgetApp.Application.Accounts.Commands.CreateAccount;
using BudgetApp.Application.Accounts.Queries.GetAccounts;
using BudgetApp.Application.Authentication.Commands.Login;
using BudgetApp.Application.Authentication.Commands.Register;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace BudgetApp.IntegrationTests.Controllers
{
    public class AccountsControllerTests : IntegrationTestBase
    {
        private Guid _userId;
        private string _authToken;

        public AccountsControllerTests(IntegrationTestFactory factory, ITestOutputHelper output)
            : base(factory, output)
        {
        }

        public override async Task InitializeAsync()
        {
            // Initialize the base test first
            await base.InitializeAsync();

            // Create a test user and authenticate
            await CreateAndAuthenticateUser();
        }

        private async Task CreateAndAuthenticateUser()
        {
            // Create a test user
            var email = $"accounts_{Guid.NewGuid()}@example.com";
            var password = "Acc0unts@123!";

            Logger.LogInformation("Creating test user for accounts tests: {Email}", email);

            // Register a new user
            var registerCommand = new RegisterUserCommand
            {
                Email = email,
                Password = password,
                Name = "Accounts Test User",
                PrimaryCurrency = "USD"
            };

            var registerResponse = await Client.PostAsJsonAsync("/api/auth/register", registerCommand);
            registerResponse.EnsureSuccessStatusCode();
            var registerResult = await registerResponse.Content.ReadFromJsonAsync<RegisterUserResult>();
            registerResult.Success.Should().BeTrue();
            _userId = registerResult.UserId;

            // Login to get auth token
            var loginCommand = new LoginUserCommand
            {
                Email = email,
                Password = password
            };

            var loginResponse = await Client.PostAsJsonAsync("/api/auth/login", loginCommand);
            loginResponse.EnsureSuccessStatusCode();
            var loginResult = await loginResponse.Content.ReadFromJsonAsync<LoginUserResult>();
            loginResult.Success.Should().BeTrue();
            _authToken = loginResult.Token;

            // Set the auth token for subsequent requests
            AuthenticateClient(_authToken);
            Logger.LogInformation("User authenticated successfully for accounts tests");
        }

        [Fact]
        public async Task GetAccounts_NoAccounts_ReturnsEmptyList()
        {
            // Act
            Logger.LogInformation("Testing GetAccounts with no accounts");
            var response = await Client.GetAsync("/api/accounts");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var accounts = await response.Content.ReadFromJsonAsync<List<AccountDto>>();
            accounts.Should().NotBeNull();
            accounts.Should().BeEmpty();
        }

        [Fact]
        public async Task GetAccounts_Unauthorized_ReturnsUnauthorized()
        {
            // Arrange - Clear authentication
            ClearAuthentication();

            // Act
            Logger.LogInformation("Testing GetAccounts without authorization");
            var response = await Client.GetAsync("/api/accounts");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task CreateAccount_ValidData_ReturnsCreated()
        {
            // Arrange
            var command = new CreateAccountCommand
            {
                Name = "Test Account",
                Description = "Test account description",
                AccountType = "Checking",
                Currency = "USD",
                InitialBalance = 1000.00m
            };

            // Act
            Logger.LogInformation("Creating a new account: {AccountName}", command.Name);
            var response = await Client.PostAsJsonAsync("/api/accounts", command);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);
            var account = await response.Content.ReadFromJsonAsync<AccountDto>();
            account.Should().NotBeNull();
            account.Name.Should().Be(command.Name);
            account.Description.Should().Be(command.Description);
            account.AccountType.Should().Be(command.AccountType);
            account.Currency.Should().Be(command.Currency);
            account.CurrentBalance.Should().Be(command.InitialBalance);
            account.Id.Should().NotBe(Guid.Empty);
        }

        [Fact]
        public async Task CreateAccount_InvalidData_ReturnsBadRequest()
        {
            // Arrange
            var command = new CreateAccountCommand
            {
                // Missing required Name
                AccountType = "Checking",
                Currency = "USD",
                InitialBalance = 1000.00m
            };

            // Act
            Logger.LogInformation("Creating an account with invalid data");
            var response = await Client.PostAsJsonAsync("/api/accounts", command);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task CreateAccount_Unauthorized_ReturnsUnauthorized()
        {
            // Arrange
            ClearAuthentication();

            var command = new CreateAccountCommand
            {
                Name = "Unauthorized Account",
                AccountType = "Checking",
                Currency = "USD",
                InitialBalance = 1000.00m
            };

            // Act
            Logger.LogInformation("Creating an account without authorization");
            var response = await Client.PostAsJsonAsync("/api/accounts", command);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task EndToEnd_CreateAndRetrieveAccounts_Success()
        {
            // Arrange - Create multiple accounts
            var checking = new CreateAccountCommand
            {
                Name = "Primary Checking",
                Description = "Main checking account",
                AccountType = "Checking",
                Currency = "USD",
                InitialBalance = 2500.00m
            };

            var savings = new CreateAccountCommand
            {
                Name = "Savings Account",
                Description = "Long term savings",
                AccountType = "Savings",
                Currency = "USD",
                InitialBalance = 10000.00m
            };

            var creditCard = new CreateAccountCommand
            {
                Name = "Credit Card",
                Description = "Monthly expenses",
                AccountType = "CreditCard",
                Currency = "USD",
                InitialBalance = -450.00m
            };

            // Act 1 - Create all accounts
            Logger.LogInformation("Creating multiple accounts for end-to-end test");

            var checkingResponse = await Client.PostAsJsonAsync("/api/accounts", checking);
            checkingResponse.EnsureSuccessStatusCode();
            var checkingAccount = await checkingResponse.Content.ReadFromJsonAsync<AccountDto>();

            var savingsResponse = await Client.PostAsJsonAsync("/api/accounts", savings);
            savingsResponse.EnsureSuccessStatusCode();
            var savingsAccount = await savingsResponse.Content.ReadFromJsonAsync<AccountDto>();

            var creditCardResponse = await Client.PostAsJsonAsync("/api/accounts", creditCard);
            creditCardResponse.EnsureSuccessStatusCode();
            var creditCardAccount = await creditCardResponse.Content.ReadFromJsonAsync<AccountDto>();

            // Act 2 - Get all accounts
            var getResponse = await Client.GetAsync("/api/accounts");
            getResponse.EnsureSuccessStatusCode();
            var accounts = await getResponse.Content.ReadFromJsonAsync<List<AccountDto>>();

            // Assert
            accounts.Should().NotBeNull();
            accounts.Should().HaveCount(3);

            // Verify all accounts are present with correct data
            accounts.Should().ContainEquivalentOf(checkingAccount, options =>
                options.ExcludingMissingMembers());

            accounts.Should().ContainEquivalentOf(savingsAccount, options =>
                options.ExcludingMissingMembers());

            accounts.Should().ContainEquivalentOf(creditCardAccount, options =>
                options.ExcludingMissingMembers());

            // Verify total balance calculations
            var totalBalance = accounts.Sum(a => a.CurrentBalance);
            totalBalance.Should().Be(12050.00m);

            // Verify accounts are for the correct user
            accounts.All(a => a.UserId == _userId).Should().BeTrue();
        }

        [Fact]
        public async Task GetAccounts_WithMultipleUsers_OnlyReturnsCurrentUserAccounts()
        {
            // Arrange - Create an account for the current user
            var userAccount = new CreateAccountCommand
            {
                Name = "Current User Account",
                AccountType = "Checking",
                Currency = "USD",
                InitialBalance = 1000.00m
            };

            var response1 = await Client.PostAsJsonAsync("/api/accounts", userAccount);
            response1.EnsureSuccessStatusCode();

            // Create a second user
            var email = $"second_{Guid.NewGuid()}@example.com";
            var password = "Second@123!";

            var registerCommand = new RegisterUserCommand
            {
                Email = email,
                Password = password,
                Name = "Second User",
                PrimaryCurrency = "EUR"
            };

            var registerResponse = await Client.PostAsJsonAsync("/api/auth/register", registerCommand);
            registerResponse.EnsureSuccessStatusCode();

            // Login as the second user
            var loginCommand = new LoginUserCommand
            {
                Email = email,
                Password = password
            };

            var loginResponse = await Client.PostAsJsonAsync("/api/auth/login", loginCommand);
            loginResponse.EnsureSuccessStatusCode();
            var loginResult = await loginResponse.Content.ReadFromJsonAsync<LoginUserResult>();

            // Authenticate as the second user
            AuthenticateClient(loginResult.Token);

            // Create an account for the second user
            var secondUserAccount = new CreateAccountCommand
            {
                Name = "Second User Account",
                AccountType = "Savings",
                Currency = "EUR",
                InitialBalance = 500.00m
            };

            var response2 = await Client.PostAsJsonAsync("/api/accounts", secondUserAccount);
            response2.EnsureSuccessStatusCode();

            // Act - Get accounts for the second user
            var getResponse = await Client.GetAsync("/api/accounts");
            getResponse.EnsureSuccessStatusCode();
            var accounts = await getResponse.Content.ReadFromJsonAsync<List<AccountDto>>();

            // Assert - Should only have the second user's account
            accounts.Should().NotBeNull();
            accounts.Should().HaveCount(1);
            accounts[0].Name.Should().Be("Second User Account");
            accounts[0].Currency.Should().Be("EUR");

            // Switch back to the first user
            AuthenticateClient(_authToken);

            // Act - Get accounts for the original user
            var getResponse2 = await Client.GetAsync("/api/accounts");
            getResponse2.EnsureSuccessStatusCode();
            var firstUserAccounts = await getResponse2.Content.ReadFromJsonAsync<List<AccountDto>>();

            // Assert - Should only have the first user's account
            firstUserAccounts.Should().NotBeNull();
            firstUserAccounts.Should().HaveCount(1);
            firstUserAccounts[0].Name.Should().Be("Current User Account");
            firstUserAccounts[0].Currency.Should().Be("USD");
        }
    }
}
