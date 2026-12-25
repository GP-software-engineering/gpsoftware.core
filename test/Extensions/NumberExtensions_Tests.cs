using System.Globalization;
using GPSoftware.Core.Extensions;

namespace GPSoftware.core.Tests.Extensions {

    public class NumberExtensions_Tests {

        [Theory]
        [InlineData(0L, "0 B")]
        [InlineData(512L, "512 B")]
        [InlineData(1024L, "1.00 KB")]
        [InlineData(1536L, "1.50 KB")]
        public void ToFileSize_ShouldFormat(long bytes, string expected) {
            bytes.ToFileSize(2, CultureInfo.InvariantCulture).ShouldBe(expected);
        }

        [Fact]
        public void ToFileSize_Int_ShouldDelegateToLong() {
            2048.ToFileSize(2, CultureInfo.InvariantCulture).ShouldBe("2.00 KB");
        }

        [Fact]
        public void ToFileSize_ShouldThrow_ForNegativeArguments() {
            Should.Throw<ArgumentOutOfRangeException>(() => (-1L).ToFileSize());
            Should.Throw<ArgumentOutOfRangeException>(() => 1024L.ToFileSize(-1));
        }

        [Theory]
        [InlineData(5, 1, 10, 5)]
        [InlineData(-5, 0, 10, 0)]
        [InlineData(50, 0, 10, 10)]
        public void Clamp_ShouldClampValue(int value, int min, int max, int expected) {
            value.Clamp(min, max).ShouldBe(expected);
        }

        [Fact]
        public void Clamp_ShouldThrow_WhenMinGreaterThanMax() {
            Should.Throw<ArgumentOutOfRangeException>(() => 5.Clamp(10, 0));
        }
    }
}