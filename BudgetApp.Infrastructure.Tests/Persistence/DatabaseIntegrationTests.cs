using BudgetApp.Infrastructure.Persistence;
using BudgetApp.Infrastructure.Tests.TestBase;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Xunit.Abstractions;

namespace BudgetApp.Infrastructure.Tests
{
    public class DatabaseIntegrationTests : PostgreSqlTestContainer
    {
        private readonly ITestOutputHelper _output;

        public DatabaseIntegrationTests(ITestOutputHelper output) : base(output)
        {
            _output = output;
        }

        [Fact]
        public async Task Database_ShouldBeCreated()
        {
            // Arrange & Act
            var databaseExists = await DbContext.Database.CanConnectAsync();

            // Assert
            databaseExists.Should().BeTrue();
        }

        [Fact]
        public async Task Database_ShouldHaveAccountsTable()
        {
            // Arrange & Act
            var tables = await DbContext.Database.SqlQuery<string>($@"
                SELECT table_name
                FROM information_schema.tables
                WHERE table_schema = 'public'
                ORDER BY table_name;").ToListAsync();

            _output.WriteLine($"Tables found: {string.Join(", ", tables)}");

            // Assert
            tables.Should().Contain("Accounts");
        }

        [Fact]
        public async Task Database_ShouldHaveIdentityTables()
        {
            // Arrange & Act
            var tables = await DbContext.Database.SqlQuery<string>($@"
                SELECT table_name
                FROM information_schema.tables
                WHERE table_schema = 'public'
                ORDER BY table_name;").ToListAsync();

            _output.WriteLine($"Tables found: {string.Join(", ", tables)}");

            // Assert
            tables.Should().Contain("RoleClaims");
            tables.Should().Contain("UserClaims");
            tables.Should().Contain("UserRoles");
            tables.Should().Contain("UserLogins");
            tables.Should().Contain("UserTokens");
        }

        [Fact]
        public async Task Database_ShouldHaveUsersTables()
        {
            // Arrange & Act
            var tables = await DbContext.Database.SqlQuery<string>($@"
                SELECT table_name
                FROM information_schema.tables
                WHERE table_schema = 'public'
                ORDER BY table_name;").ToListAsync();

            _output.WriteLine($"Tables found: {string.Join(", ", tables)}");

            // Assert
            tables.Should().Contain("Users");
            tables.Should().Contain("Roles");
        }
    }
}
