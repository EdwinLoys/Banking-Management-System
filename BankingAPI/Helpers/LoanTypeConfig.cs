using System;
using System.Collections.Generic;
using System.Linq;

namespace BankingAPI.Helpers
{
    public class LoanTypeConfig
    {
        private static readonly Dictionary<string, decimal> Rates = new(StringComparer.OrdinalIgnoreCase)
        {
            { "Personal Loan", 14.5m },
            { "Home Loan", 8.5m },
            { "Vehicle Loan", 10.5m },
            { "Business Loan", 12.0m },
        };

        public static bool IsSupported(string? loanType) =>
            !string.IsNullOrWhiteSpace(loanType) && Rates.ContainsKey(loanType.Trim());

        public static decimal GetRate(string loanType)
        {
            if (string.IsNullOrWhiteSpace(loanType))
                throw new ArgumentException("Loan type is required.", nameof(loanType));

            if (!Rates.TryGetValue(loanType.Trim(), out var rate))
                throw new ArgumentException($"Unsupported loan type: {loanType}.", nameof(loanType));

            return rate;
        }

        public static string[] GetAllTypes() => Rates.Keys.ToArray();

        // Flat-interest calculation:
        // TotalInterest = Principal * AnnualRate / 100 * Years.
        public static (decimal monthly, decimal totalInterest, decimal totalPayable)
            Calculate(decimal amount, int months, string loanType)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Loan amount must be greater than zero.");

            if (months <= 0)
                throw new ArgumentOutOfRangeException(nameof(months), "Loan duration must be greater than zero.");

            var rate = GetRate(loanType);
            var years = months / 12m;
            var totalInterest = Math.Round(amount * rate / 100m * years, 2);
            var totalPayable = amount + totalInterest;
            var monthly = Math.Round(totalPayable / months, 2);

            return (monthly, totalInterest, totalPayable);
        }
    }
}
