using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using GPSoftware.Core.Linq;

namespace GPSoftware.Core.Linq {

    /// <summary>Tests for <see cref="QueryableExtensions.ApplyFlatSearch{T}"/>.</summary>
    public class QueryableExtensions_Tests {

        private static List<Probe> CreateProbes() => new() {
            new Probe {
                Name = "Mario Rossi", Number = 42, OptionalNumber = 7, SmallNumber = 200,
                BigNumber = 5_000_000_000L, Amount = 1250.50m, OptionalAmount = 99.99m,
                Date = new DateTime(2026, 3, 12), NotSearchable = "hidden-42"
            },
            new Probe {
                Name = "Luca Bianchi", Number = 142, OptionalNumber = null, SmallNumber = 1,
                BigNumber = 1L, Amount = 10m, OptionalAmount = null,
                Date = new DateTime(2025, 1, 1), NotSearchable = "hidden-142"
            },
        };

        #region string

        [Fact]
        public void String_ShouldMatchCaseInsensitiveSubstring() {
            var result = CreateProbes().AsQueryable().ApplyFlatSearch("ROSSI").ToList();
            result.Count.ShouldBe(1);
            result[0].Name.ShouldBe("Mario Rossi");
        }

        [Fact]
        public void String_ShouldNotThrowOnNullColumn() {
            var probes = new List<Probe> { new() { Name = null, Number = 1 } };
            probes.AsQueryable().ApplyFlatSearch("rossi").ToList().ShouldBeEmpty();
        }

        #endregion

        #region integral numbers

        [Fact]
        public void Int_ShouldMatchTheExactValue() {
            var result = CreateProbes().AsQueryable().ApplyFlatSearch("142").ToList();
            result.Count.ShouldBe(1);
            result[0].Number.ShouldBe(142);
        }

        [Fact]
        public void Int_ShouldNotMatchAPartialValue() {
            // "14" must not find 142: numbers are compared for equality, not for containment.
            CreateProbes().AsQueryable().ApplyFlatSearch("14").ToList().ShouldBeEmpty();
        }

        [Fact]
        public void Int_ShouldReturnNoRowsWhenTheTermIsNotNumeric() {
            CreateProbes().AsQueryable().ApplyFlatSearch("abc").ToList().ShouldBeEmpty();
        }

        [Fact]
        public void Int_ShouldIgnoreLeadingAndTrailingSpaces() {
            CreateProbes().AsQueryable().ApplyFlatSearch("  42  ").ToList().Count.ShouldBe(1);
        }

        [Fact]
        public void Int_ShouldMatchNegativeValues() {
            var probes = new List<Probe> { new() { Name = "x", Number = -7 } };
            probes.AsQueryable().ApplyFlatSearch("-7").ToList().Count.ShouldBe(1);
        }

        [Fact]
        public void NullableInt_ShouldMatchTheValueAndSkipNulls() {
            CreateProbes().AsQueryable().ApplyFlatSearch("7").ToList().Count.ShouldBe(1);
        }

        [Fact]
        public void Byte_ShouldReturnNoRowsWhenTheTermOverflows() {
            // 999 does not fit in a byte: the candidate is discarded, so nothing matches.
            CreateProbes().AsQueryable().ApplyFlatSearch("999").ToList().ShouldBeEmpty();
            CreateProbes().AsQueryable().ApplyFlatSearch("200").ToList().Count.ShouldBe(1);
        }

        [Fact]
        public void Long_ShouldMatchTheExactValue() {
            CreateProbes().AsQueryable().ApplyFlatSearch("5000000000").ToList().Count.ShouldBe(1);
        }

        #endregion

        #region decimal and floating point

        [Fact]
        public void Decimal_ShouldMatchWithTheDotSeparator() {
            CreateProbes().AsQueryable().ApplyFlatSearch("1250.50").ToList().Count.ShouldBe(1);
        }

        [Fact]
        public void Decimal_ShouldMatchWithTheCommaSeparatorRegardlessOfTheCurrentCulture() {
            var originalCulture = CultureInfo.CurrentCulture;
            try {
                // The comma is a group separator in the invariant culture and a decimal separator in it-IT:
                // both readings are tried, so the row is found whichever culture the number was typed in.
                CultureInfo.CurrentCulture = new CultureInfo("it-IT");
                CreateProbes().AsQueryable().ApplyFlatSearch("1250,50").ToList().Count.ShouldBe(1);
                CreateProbes().AsQueryable().ApplyFlatSearch("1250.50").ToList().Count.ShouldBe(1);
            } finally {
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        [Fact]
        public void NullableDecimal_ShouldMatchTheValue() {
            CreateProbes().AsQueryable().ApplyFlatSearch("99.99").ToList().Count.ShouldBe(1);
        }

        #endregion

        #region combination and query shape

        [Fact]
        public void ShouldCombinePropertiesWithOr() {
            // "42" matches the first row both through Name ("hidden-42" is not searchable, but Number is 42)
            // and it must not match the second row.
            var result = CreateProbes().AsQueryable().ApplyFlatSearch("42").ToList();
            result.Count.ShouldBe(1);
            result[0].Number.ShouldBe(42);

            // "rossi" only matches the string column.
            CreateProbes().AsQueryable().ApplyFlatSearch("rossi").ToList().Count.ShouldBe(1);
        }

        [Fact]
        public void NotSearchableProperties_ShouldNeverBeUsed() {
            // NotSearchable contains "hidden-42" but has no attribute.
            CreateProbes().AsQueryable().ApplyFlatSearch("hidden").ToList().ShouldBeEmpty();
        }

        [Fact]
        public void UnsupportedPropertyTypes_ShouldBeIgnored() {
            var rows = new List<UnsupportedProbe> { new() { Date = new DateTime(2026, 3, 12) } };

            // A DateTime cannot be part of a flat search: the query must be returned untouched.
            rows.AsQueryable().ApplyFlatSearch("2026-03-12").ToList().Count.ShouldBe(1);
        }

        [Fact]
        public void TypeWithoutMarkedProperties_ShouldLeaveTheQueryUntouched() {
            var rows = new List<PlainProbe> { new() { Name = "Mario" } };
            rows.AsQueryable().ApplyFlatSearch("anything").ToList().Count.ShouldBe(1);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void BlankTerm_ShouldLeaveTheQueryUntouched(string? term) {
            CreateProbes().AsQueryable().ApplyFlatSearch(term!).ToList().Count.ShouldBe(2);
        }

        [Fact]
        public void NullQuery_ShouldThrow() {
            Assert.Throws<ArgumentNullException>(
                () => QueryableExtensions.ApplyFlatSearch<Probe>(null!, "42"));
        }

        #endregion

        #region OrderBy by property name

        [Fact]
        public void OrderBy_PropertyName_ShouldOrderAscending() {
            var result = CreateProbes().AsQueryable().OrderBy("Name").ToList();
            result[0].Name.ShouldBe("Luca Bianchi");
            result[1].Name.ShouldBe("Mario Rossi");
        }

        [Fact]
        public void OrderByDescending_PropertyName_ShouldOrderDescending() {
            var result = CreateProbes().AsQueryable().OrderByDescending("Number").ToList();
            result[0].Number.ShouldBe(142);
        }

        [Fact]
        public void OrderBy_PropertyName_ShouldBeCaseInsensitive() {
            var result = CreateProbes().AsQueryable().OrderBy("number").ToList();
            result[0].Number.ShouldBe(42);
        }

        [Fact]
        public void OrderBy_UnknownProperty_ShouldThrow() {
            Should.Throw<ArgumentException>(() => CreateProbes().AsQueryable().OrderBy("DoesNotExist").ToList());
        }

        #endregion

        /// <summary>Entity with every supported property type plus an unsupported one.</summary>
        private sealed class Probe {
            [FlatSearchAllowed] public string? Name { get; set; }
            [FlatSearchAllowed] public int Number { get; set; }
            [FlatSearchAllowed] public int? OptionalNumber { get; set; }
            [FlatSearchAllowed] public byte SmallNumber { get; set; }
            [FlatSearchAllowed] public long BigNumber { get; set; }
            [FlatSearchAllowed] public decimal Amount { get; set; }
            [FlatSearchAllowed] public decimal? OptionalAmount { get; set; }
            [FlatSearchAllowed] public DateTime Date { get; set; }
            public string? NotSearchable { get; set; }
        }

        /// <summary>Entity whose only marked property has an unsupported type.</summary>
        private sealed class UnsupportedProbe {
            [FlatSearchAllowed] public DateTime Date { get; set; }
        }

        /// <summary>Entity without any marked property.</summary>
        private sealed class PlainProbe {
            public string? Name { get; set; }
        }
    }
}
