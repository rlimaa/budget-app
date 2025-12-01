using BudgetApp.Infrastructure.Persistence;
using BudgetApp.Infrastructure.Tests.TestBase;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Xunit;

namespace BudgetApp.Infrastructure.Tests
{
    public class DatabaseIntegrationTests : PostgreSqlTestContainer
    {
        private AppDbContext _dbContext => (AppDbContext)DbContext;

        protected override async Task<DbContext> CreateDbContextAsync(string connectionString)
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseNpgsql(connectionString)
                .EnableSensitiveDataLogging()
                .Options;

            var context = new AppDbContext(options);
            return context;
        }

        [Fact]
        public async Task Database_ShouldBeCreated()
        {
            // Arrange & Act
            var databaseExists = await _dbContext.Database.CanConnectAsync();

            // Assert
            databaseExists.Should().BeTrue();
        }

        [Fact]
        public async Task Database_ShouldHaveAccountsTable()
        {
            // Arrange & Act
            var tables = await _dbContext.Database.SqlQuery<string>($@"
                SELECT table_name
                FROM information_schema.tables
                WHERE table_schema = 'public'
                ORDER BY table_name;").ToListAsync();

            // Assert
            tables.Should().Contain("Accounts");
        }

        [Fact]
        public async Task Database_ShouldHaveIdentityTables()
        {
            // Arrange & Act
            var tables = await _dbContext.Database.SqlQuery<string>($@"
                SELECT table_name
                FROM information_schema.tables
                WHERE table_schema = 'public'
                ORDER BY table_name;").ToListAsync();

            // Assert
            tables.Should().Contain(t => t.Contains("AspNetUsers"));
            tables.Should().Contain(t => t.Contains("AspNetRoles"));
        }
    }
}
