using BudgetApp.Domain.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BudgetApp.Application.Common.Interfaces
{
    public interface IAccountRepository
    {
        Task<Account> CreateAsync(Account account);
        Task<IEnumerable<Account>> GetByUserIdAsync(Guid userId);
        Task<Account?> GetByIdAsync(Guid id);
    }
}
