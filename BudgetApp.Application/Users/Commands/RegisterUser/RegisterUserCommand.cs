using MediatR;

namespace BudgetApp.Application.Users.Commands.RegisterUser
{
    public class RegisterUserCommand : IRequest<RegisterUserResult>
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }

    public class RegisterUserResult
    {
        public bool Success { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string? Error { get; set; }
    }
}
