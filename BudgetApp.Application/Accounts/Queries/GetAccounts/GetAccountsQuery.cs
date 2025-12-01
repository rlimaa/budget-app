using BudgetApp.Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;

namespace BudgetApp.Application.Accounts.Queries.GetAccounts
{
    public record GetAccountsQuery : IRequest<List<AccountDto>>;

    public class AccountDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Name { get; set; } = null!;
        public AccountType Type { get; set; }
        public decimal InitialBalance { get; set; }
        public decimal CurrentBalance { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
