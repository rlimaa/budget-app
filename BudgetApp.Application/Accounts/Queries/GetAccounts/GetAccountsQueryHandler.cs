using BudgetApp.Application.Common.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace BudgetApp.Application.Accounts.Queries.GetAccounts
{
    public class GetAccountsQueryHandler : IRequestHandler<GetAccountsQuery, List<AccountDto>>
    {
        private readonly IAccountRepository _accountRepository;
        private readonly ICurrentUserService _currentUserService;

        public GetAccountsQueryHandler(
            IAccountRepository accountRepository,
            ICurrentUserService currentUserService)
        {
            _accountRepository = accountRepository;
            _currentUserService = currentUserService;
        }

        public async Task<List<AccountDto>> Handle(GetAccountsQuery request, CancellationToken cancellationToken)
        {
            if (_currentUserService.UserId == null)
            {
                throw new UnauthorizedAccessException("User is not authenticated.");
            }

            var userId = _currentUserService.UserId.Value;
            var accounts = await _accountRepository.GetByUserIdAsync(userId);

            return accounts.Select(a => new AccountDto
            {
                Id = a.Id,
                UserId = a.UserId,
                Name = a.Name,
                Type = a.Type,
                InitialBalance = a.InitialBalance,
                CurrentBalance = a.CurrentBalance,
                CreatedAt = a.CreatedAt
            }).ToList();
        }
    }
}
