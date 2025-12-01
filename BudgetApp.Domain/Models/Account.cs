using BudgetApp.Domain.Enums;
using System;

namespace BudgetApp.Domain.Models
{
    public class Account
    {
        // Properties
        public Guid Id { get; private set; }
        public Guid UserId { get; private set; }
        public string Name { get; private set; }
        public AccountType Type { get; private set; }
        public decimal InitialBalance { get; private set; }
        public decimal CurrentBalance { get; private set; }
        public DateTime CreatedAt { get; private set; }

        // Private constructor to enforce factory method usage
        private Account(
            Guid id,
            Guid userId,
            string name,
            AccountType type,
            decimal initialBalance,
            decimal currentBalance,
            DateTime createdAt)
        {
            Id = id;
            UserId = userId;
            Name = name;
            Type = type;
            InitialBalance = initialBalance;
            CurrentBalance = currentBalance;
            CreatedAt = createdAt;
        }

        // Factory method
        public static Account Create(
            Guid userId,
            string name,
            AccountType type,
            decimal initialBalance)
        {
            // Validate input
            if (userId == Guid.Empty)
            {
                throw new ArgumentException("User ID cannot be empty", nameof(userId));
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Account name cannot be empty", nameof(name));
            }

            if (initialBalance < 0)
            {
                throw new ArgumentException("Initial balance cannot be negative", nameof(initialBalance));
            }

            return new Account(
                Guid.NewGuid(),
                userId,
                name,
                type,
                initialBalance,
                initialBalance,    // Current balance starts equal to initial balance
                DateTime.UtcNow    // CreatedAt is set to current UTC time
            );
        }

        // Method to update balance
        public void UpdateBalance(decimal newBalance)
        {
            CurrentBalance = newBalance;
        }
    }
}
