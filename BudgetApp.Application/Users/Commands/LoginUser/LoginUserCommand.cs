using MediatR;

namespace BudgetApp.Application.Users.Commands.LoginUser
{
    public record LoginUserCommand : IRequest<LoginUserResult>
    {
        public string Email { get; init; } = null!;
        public string Password { get; init; } = null!;
    }

    public class LoginUserResult
    {
        public bool Success { get; set; }
        public string? Token { get; set; }
        public DateTime? Expires { get; set; }
        public string? Error { get; set; }
    }
}
