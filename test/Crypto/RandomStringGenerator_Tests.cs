using GPSoftware.Core.Crypto;

namespace GPSoftware.Core.Tests.Crypto {

    public class RandomStringGenerator_Tests {

        [Fact]
        public void Generate_ShouldReturnRequestedLength_WithAlphanumericByDefault() {
            string value = RandomStringGenerator.Generate(32);

            value.Length.ShouldBe(32);
            value.All(c => RandomStringGenerator.Alphanumeric.Contains(c)).ShouldBeTrue();
        }

        [Fact]
        public void Generate_ShouldProduceDifferentValues() {
            RandomStringGenerator.Generate(64).ShouldNotBe(RandomStringGenerator.Generate(64));
        }

        [Fact]
        public void GenerateNumeric_ShouldReturnOnlyDigits() {
            string value = RandomStringGenerator.GenerateNumeric(50);

            value.Length.ShouldBe(50);
            value.All(char.IsDigit).ShouldBeTrue();
        }

        [Fact]
        public void Generate_ShouldReturnEmpty_ForZeroLength() {
            RandomStringGenerator.Generate(0).ShouldBeEmpty();
        }

        [Fact]
        public void Generate_ShouldSupportCustomAlphabet() {
            string value = RandomStringGenerator.Generate(20, "AB");

            value.Length.ShouldBe(20);
            value.All(c => c == 'A' || c == 'B').ShouldBeTrue();
        }

        [Fact]
        public void Generate_ShouldThrow_ForInvalidArguments() {
            Should.Throw<ArgumentOutOfRangeException>(() => RandomStringGenerator.Generate(-1));
            Should.Throw<ArgumentException>(() => RandomStringGenerator.Generate(5, ""));
            Should.Throw<ArgumentException>(() => RandomStringGenerator.Generate(5, new string('a', 257)));
        }
    }
}