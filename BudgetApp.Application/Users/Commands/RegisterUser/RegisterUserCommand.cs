using MediatR;
using System;

namespace BudgetApp.Application.Users.Commands.RegisterUser
{
    public record RegisterUserCommand : IRequest<RegisterUserResult>
    {
        public string Email { get; init; } = null!;
        public string Password { get; init; } = null!;
        public string Name { get; init; } = null!;
        public string? Currency { get; init; }
    }

    public class RegisterUserResult
    {
        public bool Success { get; set; }
        public Guid UserId { get; set; }
        public string? Error { get; set; }
    }
}
