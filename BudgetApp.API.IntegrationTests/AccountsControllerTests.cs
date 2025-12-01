using BudgetApp.API.Models;
using BudgetApp.Application.Accounts.Commands.CreateAccount;
using BudgetApp.Domain.Enums;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Xunit;

namespace BudgetApp.API.IntegrationTests
{
    public class AccountsControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;
        private string _authToken = string.Empty;

        public AccountsControllerTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
            _client = _factory.CreateClient();
        }

        private async Task AuthenticateAsync()
        {
            // Register a new user
            var registerModel = new
            {
                Email = $"test-{Guid.NewGuid()}@example.com",
                Password = "Password123!",
                Name = "Test User",
                Currency = "USD"
            };

            var registerContent = new StringContent(
                JsonSerializer.Serialize(registerModel),
                Encoding.UTF8,
                "application/json");

            await _client.PostAsync("/api/auth/register", registerContent);

            // Login to get token
            var loginModel = new
            {
                Email = registerModel.Email,
                Password = registerModel.Password
            };

            var loginContent = new StringContent(
                JsonSerializer.Serialize(loginModel),
                Encoding.UTF8,
                "application/json");

            var loginResponse = await _client.PostAsync("/api/auth/login", loginContent);
            var loginResponseString = await loginResponse.Content.ReadAsStringAsync();

            var loginResult = JsonSerializer.Deserialize<LoginResponseDto>(
                loginResponseString,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            _authToken = loginResult!.Token;

            // Set token in authorization header
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _authToken);
        }

        [Fact]
        public async Task CreateAndGetAccounts_ReturnsSuccessAndData()
        {
            // Arrange - Authenticate
            await AuthenticateAsync();

            // Arrange - Create account data
            var createAccountCommand = new CreateAccountCommand
            {
                Name = "Test Savings",
                Type = AccountType.Savings,
                InitialBalance = 1500
            };

            var content = new StringContent(
                JsonSerializer.Serialize(createAccountCommand),
                Encoding.UTF8,
                "application/json");

            // Act - Create account
            var createResponse = await _client.PostAsync("/api/accounts", content);
            var createResponseContent = await createResponse.Content.ReadAsStringAsync();
            var createResult = JsonSerializer.Deserialize<CreateAccountResult>(
                createResponseContent,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            // Assert - Create account
            createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
            createResult.Should().NotBeNull();
            createResult!.Name.Should().Be("Test Savings");
            createResult!.Type.Should().Be(AccountType.Savings);
            createResult!.InitialBalance.Should().Be(1500);
            createResult!.CurrentBalance.Should().Be(1500);
            createResult!.Id.Should().NotBe(Guid.Empty);

            // Act - Get accounts
            var getResponse = await _client.GetAsync("/api/accounts");
            var getResponseContent = await getResponse.Content.ReadAsStringAsync();
            var accounts = JsonSerializer.Deserialize<List<AccountDto>>(
                getResponseContent,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            // Assert - Get accounts
            getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            accounts.Should().NotBeNull();
            accounts.Should().NotBeEmpty();
            accounts.Should().Contain(a => a.Id == createResult.Id);

            var createdAccount = accounts!.Find(a => a.Id == createResult.Id);
            createdAccount.Should().NotBeNull();
            createdAccount!.Name.Should().Be("Test Savings");
            createdAccount!.Type.Should().Be(AccountType.Savings);
            createdAccount!.InitialBalance.Should().Be(1500);
            createdAccount!.CurrentBalance.Should().Be(1500);
        }
    }
}
