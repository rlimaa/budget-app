using BudgetApp.Infrastructure.Persistence;
using DotNet.Testcontainers.Builders;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Testcontainers.PostgreSql;
using Xunit;
using Xunit.Abstractions;

namespace BudgetApp.IntegrationTests
{
    public class IntegrationTestBase : IClassFixture<IntegrationTestFactory>, IAsyncLifetime
    {
        protected readonly IntegrationTestFactory Factory;
        protected readonly ITestOutputHelper Output;
        protected HttpClient Client { get; private set; }
        protected ILogger Logger { get; }

        protected IntegrationTestBase(IntegrationTestFactory factory, ITestOutputHelper output)
        {
            Factory = factory;
            Output = output;

            // Create a logger
            var loggerFactory = LoggerFactory.Create(builder =>
            {
                builder
                    .AddFilter("Microsoft", LogLevel.Warning)
                    .AddFilter("System", LogLevel.Warning)
                    .AddFilter("BudgetApp", LogLevel.Debug)
                    .AddProvider(new XUnitLoggerProvider(output));
            });

            Logger = loggerFactory.CreateLogger(GetType());
        }

        public virtual async Task InitializeAsync()
        {
            Logger.LogInformation("Initializing test class {TestClass}", GetType().Name);
            await Factory.InitializeAsync();
            Client = Factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

            Logger.LogInformation("Test client created");
        }

        public virtual Task DisposeAsync()
        {
            Logger.LogInformation("Test class {TestClass} disposal complete", GetType().Name);
            return Task.CompletedTask;
        }

        /// <summary>
        /// Authenticates the client with the provided token
        /// </summary>
        protected void AuthenticateClient(string token)
        {
            Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            Logger.LogInformation("Client authenticated with token");
        }

        /// <summary>
        /// Clears the authentication token from the client
        /// </summary>
        protected void ClearAuthentication()
        {
            Client.DefaultRequestHeaders.Authorization = null;
            Logger.LogInformation("Client authentication cleared");
        }
    }

    /// <summary>
    /// Factory that creates a test application with a real PostgreSQL database in a Docker container
    /// </summary>
    public class IntegrationTestFactory : WebApplicationFactory<Program>, IAsyncLifetime
    {
        private readonly PostgreSqlContainer _dbContainer;
        private readonly ILogger<IntegrationTestFactory> _logger;
        private bool _databaseInitialized = false;

        public IntegrationTestFactory()
        {
            // Create a logger factory
            var loggerFactory = LoggerFactory.Create(builder =>
            {
                builder
                    .AddFilter("Microsoft", LogLevel.Warning)
                    .AddFilter("System", LogLevel.Warning)
                    .AddFilter("BudgetApp", LogLevel.Debug)
                    .AddConsole();
            });

            _logger = loggerFactory.CreateLogger<IntegrationTestFactory>();
            _logger.LogInformation("Creating PostgreSQL container for integration tests");

            // Create a unique database name for each test run to avoid conflicts
            var dbName = $"budgetapp_test_{Guid.NewGuid():N}";

            // Create a PostgreSQL container
            _dbContainer = new PostgreSqlBuilder()
                .WithImage("postgres:14")
                .WithPortBinding(5432, true)
                .WithDatabase(dbName)
                .WithUsername("postgres")
                .WithPassword("postgres")
                .WithWaitStrategy(Wait.ForUnixContainer().UntilPortIsAvailable(5432))
                .Build();
        }

        public async Task InitializeAsync()
        {
            try
            {
                _logger.LogInformation("Starting PostgreSQL container");
                await _dbContainer.StartAsync();
                _logger.LogInformation("PostgreSQL container started with connection string: {ConnectionString}",
                    _dbContainer.GetConnectionString());

                // Initialize database
                await InitializeDatabaseAsync();
                _databaseInitialized = true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while initializing the test container");
                throw;
            }
        }

        private async Task InitializeDatabaseAsync()
        {
            try
            {
                _logger.LogInformation("Creating DbContext to initialize database");

                // Create database context options
                var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>()
                    .UseNpgsql(_dbContainer.GetConnectionString())
                    .EnableSensitiveDataLogging();

                // Create and initialize the database
                using (var dbContext = new AppDbContext(optionsBuilder.Options))
                {
                    _logger.LogInformation("Creating database schema");
                    await dbContext.Database.EnsureCreatedAsync();

                    // Verify database connection
                    bool canConnect = await dbContext.Database.CanConnectAsync();
                    _logger.LogInformation("Database connection test: {Status}",
                        canConnect ? "Connected" : "Failed to connect");

                    if (!canConnect)
                    {
                        throw new Exception("Failed to connect to database after creation");
                    }

                    // Verify tables
                    var tables = await dbContext.Database.SqlQuery<string>($@"
                        SELECT table_name
                        FROM information_schema.tables
                        WHERE table_schema = 'public'
                        ORDER BY table_name;").ToListAsync();

                    _logger.LogInformation("Created tables: {Tables}", string.Join(", ", tables));

                    // Verify that required tables exist
                    if (!tables.Contains("Users") || !tables.Contains("Accounts"))
                    {
                        _logger.LogError("Required tables are missing from database schema!");
                        throw new Exception("Database schema is incomplete - missing required tables");
                    }
                }

                _logger.LogInformation("Database initialized successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while initializing the database");
                throw;
            }
        }

        public new async Task DisposeAsync()
        {
            _logger.LogInformation("Stopping PostgreSQL container");
            await _dbContainer.StopAsync();
            await _dbContainer.DisposeAsync();
            await base.DisposeAsync();
            _logger.LogInformation("PostgreSQL container disposed");
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            if (!_databaseInitialized)
            {
                _logger.LogWarning("ConfigureWebHost called before database initialization was complete!");
            }

            builder.ConfigureServices(services =>
            {
                // Remove the existing DbContext registration
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));

                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                // Register the DbContext with the test container connection string
                services.AddDbContext<AppDbContext>(options =>
                {
                    options.UseNpgsql(_dbContainer.GetConnectionString())
                           .EnableSensitiveDataLogging();
                });

                // Add JWT configuration for tests
                builder.ConfigureAppConfiguration((context, config) =>
                {
                    config.AddInMemoryCollection(new Dictionary<string, string>
                    {
                        ["JwtSettings:Key"] = "super-secure-key-for-integration-testing-with-at-least-32-chars",
                        ["JwtSettings:Issuer"] = "budgetapp-test",
                        ["JwtSettings:Audience"] = "budgetapp-client-test",
                        ["JwtSettings:ExpiryMinutes"] = "60"
                    });
                });

                _logger.LogInformation("Configured web host with test database connection");
            });
        }
    }
}
