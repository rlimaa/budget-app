using System;
using BudgetApp.Domain.ValueObjects;
using BudgetApp.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace BudgetApp.Domain.Models
{
    public class User : IdentityUser<Guid>
    {
        // Custom properties that are not in IdentityUser
        public string Name { get; set; }
        public string PrimaryCurrency { get; set; }
        public UserRole Role { get; set; }

        // Email as a value object for domain logic
        private Email _emailValueObject;

        // Protected parameterless constructor for EF Core
        protected User()
        {
            // Required for EF Core
        }

        // Method to get Email as value object
        public Email GetEmailValueObject()
        {
            if (_emailValueObject == null && !string.IsNullOrEmpty(Email))
            {
                _emailValueObject = new Email(Email);
            }
            return _emailValueObject;
        }

        // Set the Email property with value object
        public void SetEmail(Email email)
        {
            if (email != null)
            {
                _emailValueObject = email;
                Email = email.Value;
            }
        }

        // Factory method
        public static User Create(string email, string name, string primaryCurrency = "USD", UserRole role = UserRole.User)
        {
            // Validate input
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

            var user = new User
            {
                Id = Guid.NewGuid(),
                UserName = email, // Set UserName to email for Identity
                Email = email,    // Set the base Email property
                Name = name,
                PrimaryCurrency = primaryCurrency,
                Role = role
            };

            // Set the email value object
            user._emailValueObject = emailObject;

            return user;
        }

        // Method to verify password - not needed as this is handled by UserManager
        public bool VerifyPassword(string rawPassword, UserManager<User> userManager)
        {
            // Delegate to UserManager for proper password verification
            return userManager.CheckPasswordAsync(this, rawPassword).Result;
        }
    }
}
