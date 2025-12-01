using FluentAssertions;
using Xunit;

namespace BudgetApp.Domain.Tests
{
    public class PlaceholderTests
    {
        [Fact]
        public void TrueIsTrue()
        {
            // Arrange
            bool value = true;

            // Act & Assert
            value.Should().BeTrue();
        }
    }
}
