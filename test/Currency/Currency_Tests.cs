using System.Globalization;
using GPSoftware.Core.Globalization;

namespace GPSoftware.Core.Tests.Currency;

public class Currency_Tests {

    [Theory]
    [InlineData("EUR", "€")]
    [InlineData("USD", "$")]
    [InlineData("GBP", "£")]
    [InlineData("DZD", "دج")]
    [InlineData("XYZ", null)] // Unknown currency returns null
    public void GetSymbolFromCurrency_ShouldReturnCorrectSymbol(string currency, string? expectedSymbol) {
        // Act
        string? result = GPSoftware.Core.Globalization.Currency.GetSymbolFromCurrency(currency);

        // Assert
        result.ShouldBe(expectedSymbol);
    }

    [Fact]
    public void FormatAmount_Extension_ShouldFormatCorrectly_WithDifferentCultures() {
        // Arrange
        decimal amount = 1250.50m;

        // Save current culture to restore it later
        var originalCulture = CultureInfo.CurrentCulture;

        try {
            // CASE 1: Test with Italian Culture (Comma decimal separator)
            // -----------------------------------------------------------
            CultureInfo.CurrentCulture = new CultureInfo("it-IT");

            // Even if we are in Italy, asking for USD should show Italian formatting numbers but Dollar symbol
            // Expected: "$ 1.250,50" (Note: placement of symbol depends on culture pattern, 
            // but usually cloning culture keeps the pattern. In IT, positive currency pattern is usually "€ n")
            // Let's rely on the fact that we swap the symbol.

            string formattedItUsd = amount.FormatAmount("USD", "C");

            // Assert: Symbol is $, separator is comma
            formattedItUsd.ShouldContain("$");
            formattedItUsd.ShouldContain("1.250,50");


            // CASE 2: Test with US Culture (Dot decimal separator)
            // ----------------------------------------------------
            CultureInfo.CurrentCulture = new CultureInfo("en-US");

            string formattedUsEur = amount.FormatAmount("EUR", "C");

            // Assert: Symbol is €, separator is dot
            formattedUsEur.ShouldContain("€");
            formattedUsEur.ShouldContain("1,250.50");

        }
        finally {
            // Cleanup: Restore original culture
            CultureInfo.CurrentCulture = originalCulture;
        }
    }

    [Fact]
    public void ToCurrencyString_ShouldFormatCorrectly_WithDifferentCultures() {
        // Arrange
        decimal amount = 1250.50m;

        // Save current culture to restore it later
        var originalCulture = CultureInfo.CurrentCulture;

        try {
            // CASE 1: Test with Italian Culture (Comma decimal separator)
            // -----------------------------------------------------------
            CultureInfo.CurrentCulture = new CultureInfo("it-IT");

            // Even if we are in Italy, asking for USD should show Italian formatting numbers but Dollar symbol
            // Expected: "$ 1.250,50" (Note: placement of symbol depends on culture pattern, 
            // but usually cloning culture keeps the pattern. In IT, positive currency pattern is usually "€ n")
            // Let's rely on the fact that we swap the symbol.

            string formattedItUsd = amount.ToCurrencyString("USD");

            // Assert: Symbol is $, separator is comma
            formattedItUsd.ShouldContain("$");
            formattedItUsd.ShouldContain("1.250,50");


            // CASE 2: Test with US Culture (Dot decimal separator)
            // ----------------------------------------------------
            CultureInfo.CurrentCulture = new CultureInfo("en-US");

            string formattedUsEur = amount.ToCurrencyString("EUR");

            // Assert: Symbol is €, separator is dot
            formattedUsEur.ShouldContain("€");
            formattedUsEur.ShouldContain("1,250.50");

        }
        finally {
            // Cleanup: Restore original culture
            CultureInfo.CurrentCulture = originalCulture;
        }
    }

    [Theory]
    [InlineData(100, "USD", "$")]
    [InlineData(100, "EUR", "€")]
    [InlineData(100, "JPY", "¥")]
    public void FormatAmount_ShouldUseCorrectSymbol(decimal amount, string currencyCode, string expectedSymbol) {
        // Act
        var result = amount.FormatAmount(currencyCode);

        // Assert
        result.ShouldContain(expectedSymbol);
    }

    [Fact]
    public void FormatAmount_ShouldFallbackToCode_IfSymbolNotFound() {
        // Arrange
        decimal amount = 100m;
        string unknownCurrency = "XXX";

        // Act
        var result = amount.FormatAmount(unknownCurrency);

        // Assert
        // Should contain "XXX" because symbol is not found
        result.ShouldContain("XXX");
    }

    [Theory]
    [InlineData("EUR", 2)]
    [InlineData("USD", 2)]
    [InlineData("JPY", 0)]
    [InlineData("KRW", 0)]
    [InlineData("BHD", 3)]
    [InlineData("KWD", 3)]
    [InlineData("OMR", 3)]
    [InlineData("TND", 3)]
    [InlineData("XXX", 2)]
    public void GetDecimalDigits_ShouldReturnExpectedDigits(string currency, int expected) {
        // Act
        int result = GPSoftware.Core.Globalization.Currency.GetDecimalDigits(currency);

        // Assert
        result.ShouldBe(expected);
    }

    [Fact]
    public void FormatAmount_ShouldRespectCurrencyDecimalDigits() {
        // JPY has 0 decimal digits
        string jpyEnUs = 185m.FormatAmount("JPY", new CultureInfo("en-US"));
        jpyEnUs.ShouldBe("¥185");
        jpyEnUs.ShouldNotContain(".00");

        string jpyItIt = 185m.FormatAmount("JPY", new CultureInfo("it-IT"));
        jpyItIt.ShouldContain("185");
        jpyItIt.ShouldNotContain(",00");

        // BHD has 3 decimal digits
        string bhdEnUs = 1234.567m.FormatAmount("BHD", new CultureInfo("en-US"));
        bhdEnUs.ShouldContain("1,234.567");
        bhdEnUs.ShouldContain("د.ب");
    }

    [Fact]
    public void FormatAmount_WithCultureOverload_ShouldBeIndependentFromCurrentCulture() {
        var originalCulture = CultureInfo.CurrentCulture;
        try {
            CultureInfo.CurrentCulture = new CultureInfo("en-US");

            // Explicit Italian culture must win over the current (en-US) culture.
            string result = 1250.50m.FormatAmount("EUR", new CultureInfo("it-IT"));

            result.ShouldContain("1.250,50");
            result.ShouldContain("€");
            result.ShouldNotContain("1,250.50");
        }
        finally {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }

    [Fact]
    public void FormatAmount_ShouldNotBeAffectedByNumberDecimalDigitsOverride() {
        var originalCulture = CultureInfo.CurrentCulture;
        try {
            // Simulate a machine/OS regional override with 3 "number" decimal digits (the original bug).
            var culture = new CultureInfo("it-IT");
            culture.NumberFormat.NumberDecimalDigits = 3;
            CultureInfo.CurrentCulture = culture;

            // EUR must still format with 2 decimals (CurrencyDecimalDigits), never 3.
            string result = 185m.FormatAmount("EUR");

            result.ShouldContain("185,00");
            result.ShouldNotContain("185,000");
        }
        finally {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }

    [Fact]
    public void CreateCurrencyNumberFormat_ShouldSetSymbolAndDecimalDigits() {
        var nfiBhd = GPSoftware.Core.Globalization.Currency.CreateCurrencyNumberFormat("BHD", new CultureInfo("it-IT"));
        nfiBhd.CurrencySymbol.ShouldBe("د.ب");
        nfiBhd.CurrencyDecimalDigits.ShouldBe(3);

        var nfiJpy = GPSoftware.Core.Globalization.Currency.CreateCurrencyNumberFormat("JPY", new CultureInfo("it-IT"));
        nfiJpy.CurrencySymbol.ShouldBe("¥");
        nfiJpy.CurrencyDecimalDigits.ShouldBe(0);
    }

    [Fact]
    public void TryGetSymbolFromCurrency_ShouldReturnExpectedResult() {
        GPSoftware.Core.Globalization.Currency.TryGetSymbolFromCurrency("EUR", out string? eur).ShouldBeTrue();
        eur.ShouldBe("€");

        GPSoftware.Core.Globalization.Currency.TryGetSymbolFromCurrency("XYZ", out string? unknown).ShouldBeFalse();
        unknown.ShouldBeNull();

        GPSoftware.Core.Globalization.Currency.TryGetSymbolFromCurrency("  ", out string? empty).ShouldBeFalse();
        empty.ShouldBeNull();
    }

    [Theory]
    [InlineData("eur", "EUR")]
    [InlineData(" usd ", "USD")]
    [InlineData("Jpy", "JPY")]
    public void NormalizeCurrencyCode_ShouldNormalize(string input, string expected) {
        GPSoftware.Core.Globalization.Currency.NormalizeCurrencyCode(input).ShouldBe(expected);
    }

    [Theory]
    [InlineData("EURO")]
    [InlineData("EU")]
    [InlineData("E1R")]
    [InlineData("")]
    public void NormalizeCurrencyCode_ShouldThrow_OnInvalidCode(string input) {
        Should.Throw<ArgumentException>(() => GPSoftware.Core.Globalization.Currency.NormalizeCurrencyCode(input));
    }

    [Fact]
    public void FormatAmount_ShouldSupportNumericOverloads() {
        var enUs = new CultureInfo("en-US");

        100.FormatAmount("EUR", enUs).ShouldContain("100.00");
        100L.FormatAmount("EUR", enUs).ShouldContain("100.00");
        100f.FormatAmount("EUR", enUs).ShouldContain("100.00");
        100.0d.FormatAmount("EUR", enUs).ShouldContain("100.00");
    }

    [Fact]
    public void FormatAmount_Double_ShouldThrowArgumentOutOfRange_OnNonFiniteOrOverflow() {
        Should.Throw<ArgumentOutOfRangeException>(() => double.NaN.FormatAmount("EUR"));
        Should.Throw<ArgumentOutOfRangeException>(() => double.PositiveInfinity.FormatAmount("EUR"));
        Should.Throw<ArgumentOutOfRangeException>(() => 1e300d.FormatAmount("EUR"));
    }

    [Fact]
    public void FormatAmount_Double_ShouldNotThrowOverflowException() {
        var ex = Should.Throw<Exception>(() => double.NaN.FormatAmount("EUR"));
        ex.ShouldNotBeOfType<OverflowException>();
    }

    [Fact]
    public void ObsoleteToString_ShouldDelegateToFormatAmount() {
        const decimal amount = 1250.50m;

#pragma warning disable CS0618 // Type or member is obsolete
        string legacy = amount.ToString("C", "USD");
#pragma warning restore CS0618
        string viaNew = amount.FormatAmount("USD", "C");

        legacy.ShouldBe(viaNew);
    }

    [Theory]
    [InlineData("KGS", "сом")]
    [InlineData("UZS", "so'm")]
    public void GetSymbolFromCurrency_ShouldReturnCorrectedSymbols(string currency, string expected) {
        GPSoftware.Core.Globalization.Currency.GetSymbolFromCurrency(currency).ShouldBe(expected);
    }
}
