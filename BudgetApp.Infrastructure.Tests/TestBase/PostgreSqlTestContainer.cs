using DotNet.Testcontainers.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using Testcontainers.PostgreSql;
using Xunit;

namespace BudgetApp.Infrastructure.Tests.TestBase
{
    public abstract class PostgreSqlTestContainer : Xunit.IAsyncLifetime
    {
        private readonly PostgreSqlContainer _postgreSqlContainer;
        protected DbContext DbContext { get; private set; }

        protected PostgreSqlTestContainer()
        {
            _postgreSqlContainer = new PostgreSqlBuilder()
                .WithImage("postgres:14")
                .WithPortBinding(5432, true)
                .WithDatabase("testdb")
                .WithUsername("postgres")
                .WithPassword("postgres")
                .WithWaitStrategy(Wait.ForUnixContainer().UntilPortIsAvailable(5432))
                .Build();
        }

        protected string GetConnectionString()
        {
            return _postgreSqlContainer.GetConnectionString();
        }

        protected abstract Task<DbContext> CreateDbContextAsync(string connectionString);

        public async Task InitializeAsync()
        {
            await _postgreSqlContainer.StartAsync();
            var connectionString = _postgreSqlContainer.GetConnectionString();
            DbContext = await CreateDbContextAsync(connectionString);
            await SetupDatabaseAsync(DbContext);
        }

        protected virtual async Task SetupDatabaseAsync(DbContext dbContext)
        {
            await dbContext.Database.MigrateAsync();
        }

        public async Task DisposeAsync()
        {
            if (DbContext != null)
            {
                await DbContext.DisposeAsync();
            }

            await _postgreSqlContainer.StopAsync();
            await _postgreSqlContainer.DisposeAsync();
        }
    }
}
