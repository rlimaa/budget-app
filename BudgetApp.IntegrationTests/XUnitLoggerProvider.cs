using Microsoft.Extensions.Logging;
using System;
using Xunit.Abstractions;

namespace BudgetApp.IntegrationTests
{
    public class XUnitLoggerProvider : ILoggerProvider
    {
        private readonly ITestOutputHelper _testOutputHelper;

        public XUnitLoggerProvider(ITestOutputHelper testOutputHelper)
        {
            _testOutputHelper = testOutputHelper;
        }

        public ILogger CreateLogger(string categoryName)
            => new XUnitLogger(_testOutputHelper, categoryName);

        public void Dispose()
        { }

        private class XUnitLogger : ILogger
        {
            private readonly ITestOutputHelper _testOutputHelper;
            private readonly string _categoryName;

            public XUnitLogger(ITestOutputHelper testOutputHelper, string categoryName)
            {
                _testOutputHelper = testOutputHelper;
                _categoryName = categoryName;
            }

            public IDisposable BeginScope<TState>(TState state)
                => NoopDisposable.Instance;

            public bool IsEnabled(LogLevel logLevel)
                => true;

            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
            {
                try
                {
                    _testOutputHelper.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] [{logLevel}] [{_categoryName}] {formatter(state, exception)}");

                    if (exception != null)
                        _testOutputHelper.WriteLine($"Exception: {exception}");
                }
                catch (InvalidOperationException)
                {
                    // Test output helper might throw if the test has completed
                    // This happens during cleanup when tests are already finished
                }
            }

            private class NoopDisposable : IDisposable
            {
                public static NoopDisposable Instance = new();
                public void Dispose() { }
            }
        }
    }
}
