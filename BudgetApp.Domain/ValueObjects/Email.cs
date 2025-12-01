using System;
using System.Text.RegularExpressions;

namespace BudgetApp.Domain.ValueObjects
{
    public class Email
    {
        private static readonly Regex EmailRegex = new Regex(
            @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase
        );

        public string Value { get; }

        public Email(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException("Email cannot be empty", nameof(email));
            }

            if (!EmailRegex.IsMatch(email))
            {
                throw new ArgumentException("Invalid email format", nameof(email));
            }

            Value = email.ToLowerInvariant();
        }

        public override string ToString()
        {
            return Value;
        }

        public override bool Equals(object? obj)
        {
            if (obj is Email other)
            {
                return string.Equals(Value, other.Value, StringComparison.OrdinalIgnoreCase);
            }
            return false;
        }

        public override int GetHashCode()
        {
            return Value.ToLowerInvariant().GetHashCode();
        }

        // Implicit conversion to string
        public static implicit operator string(Email email) => email.Value;
    }
}
