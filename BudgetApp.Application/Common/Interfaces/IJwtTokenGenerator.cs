using BudgetApp.Domain.Models;

namespace BudgetApp.Application.Common.Interfaces
{
    public interface IJwtTokenGenerator
    {
        (string token, DateTime expiration) GenerateToken(User user);
    }
}
