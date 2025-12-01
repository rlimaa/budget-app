using BudgetApp.Application.Authentication.Commands.Login;
using BudgetApp.Application.Authentication.Commands.Register;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using System;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace BudgetApp.IntegrationTests.Controllers
{
    public class AuthControllerTests : IntegrationTestBase
    {
        public AuthControllerTests(IntegrationTestFactory factory, ITestOutputHelper output)
            : base(factory, output)
        {
        }

        [Fact]
        public async Task Register_ValidUser_ReturnsSuccess()
        {
            // Arrange
            var email = $"test_{Guid.NewGuid()}@example.com";
            Logger.LogInformation("Testing registration with email: {Email}", email);

            var command = new RegisterUserCommand
            {
                Email = email,
                Password = "P@ssword123!",
                Name = "Test User",
                PrimaryCurrency = "USD"
            };

            // Act
            Logger.LogInformation("Sending registration request");
            var response = await Client.PostAsJsonAsync("/api/auth/register", command);
            Logger.LogInformation("Registration response status code: {StatusCode}", response.StatusCode);

            if (response.StatusCode != HttpStatusCode.OK)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Logger.LogError("Registration error response: {Error}", errorContent);
            }

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var result = await response.Content.ReadFromJsonAsync<RegisterUserResult>();
            result.Should().NotBeNull();
            result.Success.Should().BeTrue();
            result.UserId.Should().NotBe(Guid.Empty);
        }

        [Fact]
        public async Task Register_InvalidEmail_ReturnsBadRequest()
        {
            // Arrange
            Logger.LogInformation("Testing registration with invalid email");
            var command = new RegisterUserCommand
            {
                Email = "invalid-email",
                Password = "P@ssword123!",
                Name = "Test User",
                PrimaryCurrency = "USD"
            };

            // Act
            var response = await Client.PostAsJsonAsync("/api/auth/register", command);
            Logger.LogInformation("Invalid email response status code: {StatusCode}", response.StatusCode);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            var result = await response.Content.ReadFromJsonAsync<RegisterUserResult>();
            result.Should().NotBeNull();
            result.Success.Should().BeFalse();
            result.Error.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public async Task Register_WeakPassword_ReturnsBadRequest()
        {
            // Arrange
            var email = $"weakpwd_{Guid.NewGuid()}@example.com";
            Logger.LogInformation("Testing registration with weak password");
            var command = new RegisterUserCommand
            {
                Email = email,
                Password = "weak",
                Name = "Test User",
                PrimaryCurrency = "USD"
            };

            // Act
            var response = await Client.PostAsJsonAsync("/api/auth/register", command);
            Logger.LogInformation("Weak password response status code: {StatusCode}", response.StatusCode);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            var result = await response.Content.ReadFromJsonAsync<RegisterUserResult>();
            result.Should().NotBeNull();
            result.Success.Should().BeFalse();
            result.Error.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public async Task Register_MissingRequiredFields_ReturnsBadRequest()
        {
            // Arrange
            Logger.LogInformation("Testing registration with missing fields");
            var command = new RegisterUserCommand
            {
                Email = "test@example.com",
                Password = "P@ssword123!",
                // Missing name and currency
            };

            // Act
            var response = await Client.PostAsJsonAsync("/api/auth/register", command);
            Logger.LogInformation("Missing fields response status code: {StatusCode}", response.StatusCode);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Register_WithDuplicateEmail_ReturnsBadRequest()
        {
            // Arrange
            var email = $"duplicate_{Guid.NewGuid()}@example.com";
            Logger.LogInformation("Testing duplicate email registration with: {Email}", email);

            var command1 = new RegisterUserCommand
            {
                Email = email,
                Password = "P@ssword123!",
                Name = "Test User 1",
                PrimaryCurrency = "USD"
            };

            var command2 = new RegisterUserCommand
            {
                Email = email,
                Password = "P@ssword123!",
                Name = "Test User 2",
                PrimaryCurrency = "USD"
            };

            // Act - Register first user
            var response1 = await Client.PostAsJsonAsync("/api/auth/register", command1);
            Logger.LogInformation("First registration response: {StatusCode}", response1.StatusCode);
            response1.EnsureSuccessStatusCode(); // Ensure first registration succeeded

            // Act - Try to register second user with same email
            var response2 = await Client.PostAsJsonAsync("/api/auth/register", command2);
            Logger.LogInformation("Duplicate email registration response: {StatusCode}", response2.StatusCode);

            // Assert
            response2.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            var result = await response2.Content.ReadFromJsonAsync<RegisterUserResult>();
            result.Should().NotBeNull();
            result.Success.Should().BeFalse();
            result.Error.Should().Contain("already").Or.Contain("exist");
        }

        [Fact]
        public async Task Login_ValidCredentials_ReturnsToken()
        {
            // Arrange - First register a user
            var email = $"login_{Guid.NewGuid()}@example.com";
            var password = "P@ssword123!";
            Logger.LogInformation("Testing login flow with email: {Email}", email);

            var registerCommand = new RegisterUserCommand
            {
                Email = email,
                Password = password,
                Name = "Login Test User",
                PrimaryCurrency = "USD"
            };

            // Register the user
            var registerResponse = await Client.PostAsJsonAsync("/api/auth/register", registerCommand);
            Logger.LogInformation("Registration for login test response: {StatusCode}", registerResponse.StatusCode);
            registerResponse.EnsureSuccessStatusCode();

            // Arrange login command
            var loginCommand = new LoginUserCommand
            {
                Email = email,
                Password = password
            };

            // Act
            Logger.LogInformation("Sending login request");
            var response = await Client.PostAsJsonAsync("/api/auth/login", loginCommand);
            Logger.LogInformation("Login response status code: {StatusCode}", response.StatusCode);

            if (response.StatusCode != HttpStatusCode.OK)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Logger.LogError("Login error response: {Error}", errorContent);
            }

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var result = await response.Content.ReadFromJsonAsync<LoginUserResult>();
            result.Should().NotBeNull();
            result.Success.Should().BeTrue();
            result.Token.Should().NotBeNullOrEmpty();
            result.Email.Should().Be(email);
            result.Name.Should().Be("Login Test User");
            result.UserId.Should().NotBe(Guid.Empty);
        }

        [Fact]
        public async Task Login_InvalidCredentials_ReturnsUnauthorized()
        {
            // Arrange
            Logger.LogInformation("Testing login with invalid credentials");
            var loginCommand = new LoginUserCommand
            {
                Email = "nonexistent@example.com",
                Password = "WrongPassword"
            };

            // Act
            var response = await Client.PostAsJsonAsync("/api/auth/login", loginCommand);
            Logger.LogInformation("Invalid credentials login response: {StatusCode}", response.StatusCode);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
            var result = await response.Content.ReadFromJsonAsync<LoginUserResult>();
            result.Should().NotBeNull();
            result.Success.Should().BeFalse();
            result.Error.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public async Task Login_CorrectEmailWrongPassword_ReturnsUnauthorized()
        {
            // Arrange - First register a user
            var email = $"wrongpwd_{Guid.NewGuid()}@example.com";
            var password = "P@ssword123!";
            Logger.LogInformation("Testing login with wrong password for email: {Email}", email);

            var registerCommand = new RegisterUserCommand
            {
                Email = email,
                Password = password,
                Name = "Wrong Password Test",
                PrimaryCurrency = "USD"
            };

            // Register the user
            var registerResponse = await Client.PostAsJsonAsync("/api/auth/register", registerCommand);
            registerResponse.EnsureSuccessStatusCode();

            // Arrange login command with wrong password
            var loginCommand = new LoginUserCommand
            {
                Email = email,
                Password = "WrongP@ssword123!"
            };

            // Act
            var response = await Client.PostAsJsonAsync("/api/auth/login", loginCommand);
            Logger.LogInformation("Wrong password login response: {StatusCode}", response.StatusCode);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
            var result = await response.Content.ReadFromJsonAsync<LoginUserResult>();
            result.Should().NotBeNull();
            result.Success.Should().BeFalse();
            result.Error.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public async Task Login_EmptyCredentials_ReturnsBadRequest()
        {
            // Arrange
            Logger.LogInformation("Testing login with empty credentials");
            var loginCommand = new LoginUserCommand
            {
                Email = "",
                Password = ""
            };

            // Act
            var response = await Client.PostAsJsonAsync("/api/auth/login", loginCommand);
            Logger.LogInformation("Empty credentials login response: {StatusCode}", response.StatusCode);

            // Assert
            response.StatusCode.Should().BeOneOf(HttpStatusCode.BadRequest, HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task EndToEnd_RegisterAndLoginFlow_Success()
        {
            // Arrange - Create a user for registration
            var email = $"endtoend_{Guid.NewGuid()}@example.com";
            var password = "EndT0End@123!";
            var userName = "End to End Test";

            Logger.LogInformation("Testing complete end-to-end auth flow for: {Email}", email);

            var registerCommand = new RegisterUserCommand
            {
                Email = email,
                Password = password,
                Name = userName,
                PrimaryCurrency = "EUR"
            };

            // Act 1 - Register the user
            var registerResponse = await Client.PostAsJsonAsync("/api/auth/register", registerCommand);
            registerResponse.EnsureSuccessStatusCode();
            var registerResult = await registerResponse.Content.ReadFromJsonAsync<RegisterUserResult>();

            // Assert 1 - Registration successful
            registerResult.Should().NotBeNull();
            registerResult.Success.Should().BeTrue();
            registerResult.UserId.Should().NotBe(Guid.Empty);

            // Act 2 - Login with the registered user
            var loginCommand = new LoginUserCommand
            {
                Email = email,
                Password = password
            };

            var loginResponse = await Client.PostAsJsonAsync("/api/auth/login", loginCommand);
            loginResponse.EnsureSuccessStatusCode();
            var loginResult = await loginResponse.Content.ReadFromJsonAsync<LoginUserResult>();

            // Assert 2 - Login successful with correct user data
            loginResult.Should().NotBeNull();
            loginResult.Success.Should().BeTrue();
            loginResult.Token.Should().NotBeNullOrEmpty();
            loginResult.Email.Should().Be(email);
            loginResult.Name.Should().Be(userName);
            loginResult.UserId.Should().Be(registerResult.UserId);

            // Verify token works by authenticating the client
            AuthenticateClient(loginResult.Token);

            // Further tests could be added here to verify authenticated requests work
        }
    }
}
