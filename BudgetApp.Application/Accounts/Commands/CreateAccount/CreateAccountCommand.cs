using BudgetApp.Domain.Enums;
using MediatR;
using System;

namespace BudgetApp.Application.Accounts.Commands.CreateAccount
{
    public record CreateAccountCommand : IRequest<CreateAccountResult>
    {
        public string Name { get; init; } = null!;
        public AccountType Type { get; init; }
        public decimal InitialBalance { get; init; }
    }

    public class CreateAccountResult
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public AccountType Type { get; set; }
        public decimal InitialBalance { get; set; }
        public decimal CurrentBalance { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
