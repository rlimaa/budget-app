using BudgetApp.Application.Common.Interfaces;
using BudgetApp.Domain.Models;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace BudgetApp.Application.Accounts.Commands.CreateAccount
{
    public class CreateAccountCommandHandler : IRequestHandler<CreateAccountCommand, CreateAccountResult>
    {
        private readonly IAccountRepository _accountRepository;
        private readonly ICurrentUserService _currentUserService;

        public CreateAccountCommandHandler(
            IAccountRepository accountRepository,
            ICurrentUserService currentUserService)
        {
            _accountRepository = accountRepository;
            _currentUserService = currentUserService;
        }

        public async Task<CreateAccountResult> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
        {
            if (_currentUserService.UserId == null)
            {
                throw new UnauthorizedAccessException("User is not authenticated.");
            }

            var userId = _currentUserService.UserId.Value;

            var account = Account.Create(
                userId,
                request.Name,
                request.Type,
                request.InitialBalance);

            var createdAccount = await _accountRepository.CreateAsync(account);

            return new CreateAccountResult
            {
                Id = createdAccount.Id,
                Name = createdAccount.Name,
                Type = createdAccount.Type,
                InitialBalance = createdAccount.InitialBalance,
                CurrentBalance = createdAccount.CurrentBalance,
                CreatedAt = createdAccount.CreatedAt
            };
        }
    }
}
