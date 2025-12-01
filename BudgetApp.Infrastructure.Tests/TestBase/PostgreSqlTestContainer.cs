using BudgetApp.Infrastructure.Persistence;
using DotNet.Testcontainers.Builders;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using Testcontainers.PostgreSql;
using Xunit;
using Xunit.Abstractions;

namespace BudgetApp.Infrastructure.Tests.TestBase
{
    public abstract class PostgreSqlTestContainer : Xunit.IAsyncLifetime
    {
        private readonly PostgreSqlContainer _postgreSqlContainer;
        protected AppDbContext DbContext { get; private set; }
        private readonly ITestOutputHelper _output;

        protected PostgreSqlTestContainer(ITestOutputHelper output = null)
        {
            _output = output;

            // Log initialization process
            LogMessage("Creating PostgreSQL container...");

            _postgreSqlContainer = new PostgreSqlBuilder()
                .WithImage("postgres:14")
                .WithPortBinding(5432, true)
                .WithDatabase("testdb")
                .WithUsername("postgres")
                .WithPassword("postgres")
                .WithWaitStrategy(Wait.ForUnixContainer().UntilPortIsAvailable(5432))
                .Build();
        }

        protected void LogMessage(string message)
        {
            Console.WriteLine(message);
            _output?.WriteLine(message);
        }

        protected string GetConnectionString()
        {
            return _postgreSqlContainer.GetConnectionString();
        }

        protected virtual DbContextOptions<AppDbContext> CreateDbContextOptions(string connectionString)
        {
            return new DbContextOptionsBuilder<AppDbContext>()
                .UseNpgsql(connectionString)
                .EnableSensitiveDataLogging()
                .Options;
        }

        public async Task InitializeAsync()
        {
            try
            {
                LogMessage("Starting container...");
                await _postgreSqlContainer.StartAsync();

                LogMessage("Container started, getting connection string...");
                var connectionString = _postgreSqlContainer.GetConnectionString();
                LogMessage($"Using connection string: {connectionString}");

                var options = CreateDbContextOptions(connectionString);
                DbContext = new AppDbContext(options);

                LogMessage("Setting up database schema...");
                await SetupDatabaseAsync();

                LogMessage("Database setup complete");

                // Verify tables exist
                var tables = await DbContext.Database.SqlQuery<string>($@"
                    SELECT table_name
                    FROM information_schema.tables
                    WHERE table_schema = 'public'
                    ORDER BY table_name;").ToListAsync();

                LogMessage($"Tables created: {string.Join(", ", tables)}");
            }
            catch (Exception ex)
            {
                LogMessage($"ERROR initializing test container: {ex}");
                throw;
            }
        }

        protected virtual async Task SetupDatabaseAsync()
        {
            try
            {
                // First ensure the database is deleted to start fresh
                LogMessage("Ensuring database is deleted...");
                await DbContext.Database.EnsureDeletedAsync();

                // Then create the database with all tables
                LogMessage("Creating database with schema...");
                await DbContext.Database.EnsureCreatedAsync();

                // Verify database connection
                LogMessage("Verifying connection...");
                bool canConnect = await DbContext.Database.CanConnectAsync();
                LogMessage($"Connection status: {(canConnect ? "Connected" : "Failed to connect")}");

                if (!canConnect)
                {
                    throw new Exception("Failed to connect to database after creation");
                }

                LogMessage("Database created successfully");
            }
            catch (Exception ex)
            {
                LogMessage($"ERROR setting up database: {ex}");
                throw;
            }
        }

        public async Task DisposeAsync()
        {
            try
            {
                if (DbContext != null)
                {
                    LogMessage("Disposing DbContext...");
                    await DbContext.DisposeAsync();
                    DbContext = null;
                }

                if (_postgreSqlContainer != null)
                {
                    LogMessage("Stopping container...");
                    await _postgreSqlContainer.StopAsync();
                    await _postgreSqlContainer.DisposeAsync();
                    LogMessage("Container stopped and disposed");
                }
            }
            catch (Exception ex)
            {
                LogMessage($"Error during disposal: {ex}");
                throw;
            }
        }
    }
}
