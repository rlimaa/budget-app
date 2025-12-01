using System;
using BudgetApp.Domain.ValueObjects;
using BudgetApp.Domain.Enums;

namespace BudgetApp.Domain.Models
{
    public class User
    {
        // Properties
        public Guid Id { get; private set; }
        public Email Email { get; private set; }
        public string PasswordHash { get; private set; }
        public string Name { get; private set; }
        public string PrimaryCurrency { get; private set; }
        public UserRole Role { get; private set; }

        // Private constructor to enforce factory method usage
        private User(Guid id, Email email, string passwordHash, string name, string primaryCurrency, UserRole role)
        {
            Id = id;
            Email = email;
            PasswordHash = passwordHash;
            Name = name;
            PrimaryCurrency = primaryCurrency;
            Role = role;
        }

        // Factory method
        public static User Create(string email, string passwordHash, string name, string primaryCurrency = "USD", UserRole role = UserRole.User)
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(passwordHash))
            {
                throw new ArgumentException("Password hash cannot be empty", nameof(passwordHash));
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Name cannot be empty", nameof(name));
            }

            if (string.IsNullOrWhiteSpace(primaryCurrency))
            {
                throw new ArgumentException("Primary currency cannot be empty", nameof(primaryCurrency));
            }

            // Create Email value object (this will validate the email format)
            var emailObject = new Email(email);

            return new User(
                Guid.NewGuid(),
                emailObject,
                passwordHash,
                name,
                primaryCurrency,
                role
            );
        }

        // Method to verify password
        public bool VerifyPassword(string rawPassword)
        {
            // This is a placeholder implementation
            // In a real app, we'd use a proper password hashing library like BCrypt
            return !string.IsNullOrEmpty(rawPassword) && PasswordHash == rawPassword;
        }
    }
}
