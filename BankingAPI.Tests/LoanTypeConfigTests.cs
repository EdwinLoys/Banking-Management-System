using BankingAPI.Helpers;
using Xunit;

namespace BankingAPI.Tests;

public class LoanTypeConfigTests
{
    [Theory]
    [InlineData("Personal Loan", 14.5)]
    [InlineData("Home Loan", 8.5)]
    [InlineData("Vehicle Loan", 10.5)]
    [InlineData("Business Loan", 12.0)]
    public void GetRate_ReturnsConfiguredAnnualRate(string loanType, double expectedRate)
    {
        var rate = LoanTypeConfig.GetRate(loanType);

        Assert.Equal((decimal)expectedRate, rate);
    }

    [Fact]
    public void GetRate_IsCaseInsensitiveAndTrimsWhitespace()
    {
        Assert.Equal(8.5m, LoanTypeConfig.GetRate("  HOME LOAN "));
    }

    [Fact]
    public void GetAllTypes_ReturnsFourSupportedLoanTypes()
    {
        var types = LoanTypeConfig.GetAllTypes();

        Assert.Equal(4, types.Length);
        Assert.Contains("Personal Loan", types);
        Assert.Contains("Home Loan", types);
        Assert.Contains("Vehicle Loan", types);
        Assert.Contains("Business Loan", types);
    }

    [Fact]
    public void Calculate_UsesFlatInterestFormula()
    {
        var result = LoanTypeConfig.Calculate(100000m, 12, "Personal Loan");

        Assert.Equal(14500m, result.totalInterest);
        Assert.Equal(114500m, result.totalPayable);
        Assert.Equal(9541.67m, result.monthly);
    }

    [Fact]
    public void Calculate_RoundsInterestToTwoDecimalPlaces()
    {
        var result = LoanTypeConfig.Calculate(12345.67m, 18, "Vehicle Loan");

        Assert.Equal(1944.44m, result.totalInterest);
        Assert.Equal(14290.11m, result.totalPayable);
        Assert.Equal(793.9m, result.monthly);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Calculate_RejectsNonPositiveLoanAmount(decimal amount)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => LoanTypeConfig.Calculate(amount, 12, "Personal Loan"));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-12)]
    public void Calculate_RejectsNonPositiveDuration(int months)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => LoanTypeConfig.Calculate(100000m, months, "Personal Loan"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("Unknown Loan")]
    public void GetRate_RejectsUnsupportedLoanTypes(string loanType)
    {
        Assert.Throws<ArgumentException>(() => LoanTypeConfig.GetRate(loanType));
    }
}
