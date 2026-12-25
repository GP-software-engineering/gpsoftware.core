using System.Text.RegularExpressions;
using GPSoftware.Core.Crypto;


namespace GPSoftware.Core.Tests.Crypto {

    public class Hasher_Tests {

        public Hasher_Tests() {
        }

        [Fact]
        public void ComputeSha1Hash_Test() {
            // prepare
            string input = "this is a test message to hash";

            // run
            string output = Hasher.ComputeSha1Hash(input);

            // assert
            output.ShouldNotBeNullOrWhiteSpace();
            output.Length.ShouldBe(40);
            Regex.IsMatch(output, "^[0-9a-fA-F]{40}$", RegexOptions.Compiled).ShouldBeTrue();
        }

        [Fact]
        public void ComputeSha256Hash_Test() {
            // prepare
            string input = "this is a test message to hash";

            // run
            string output = Hasher.ComputeSha256Hash(input);

            // assert
            output.ShouldNotBeNullOrEmpty();
            output.Length.ShouldBe(64);
            Regex.IsMatch(output, "^[0-9a-fA-F]{64}$", RegexOptions.Compiled).ShouldBeTrue();
        }

        [Fact]
        public void Extension_ToSha256_ShouldMatchStaticMethod() {
            // prepare
            string input = "Crypto check";

            // run
            string staticResult = Hasher.ComputeSha256Hash(input);
            string extensionResult = input.ToSha256();

            // assert
            extensionResult.ShouldBe(staticResult);
            extensionResult.Length.ShouldBe(64);
        }

        [Fact]
        public void Extension_ToSha1_ShouldMatchStaticMethod() {
            // prepare
            string input = "Crypto check";

            // run
            string staticResult = Hasher.ComputeSha1Hash(input);
            string extensionResult = input.ToSha1();

            // assert
            extensionResult.ShouldBe(staticResult);
            extensionResult.Length.ShouldBe(40);
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public void ComputeSha256_EmptyInput_ShouldReturnEmpty(string? input) {
            // run
            // The updated code handles null/empty gracefully
            string output = (input ?? "").ToSha256();

            // assert
            output.ShouldBeEmpty();
        }

        [Fact]
        public void ComputeSha512Hash_ShouldReturn128HexChars() {
            string output = Hasher.ComputeSha512Hash("hello");
            output.Length.ShouldBe(128);
            Regex.IsMatch(output, "^[0-9a-fA-F]{128}$").ShouldBeTrue();
        }

        [Fact]
        public void ComputeMd5Hash_ShouldReturn32HexChars() {
            string output = Hasher.ComputeMd5Hash("hello");
            output.Length.ShouldBe(32);
        }

        [Fact]
        public void ComputeMd5Hash_ShouldMatchKnownValue() {
            // MD5("hello") = 5d41402abc4b2a76b9719d911017c592
            Hasher.ComputeMd5Hash("hello").ShouldBe("5D41402ABC4B2A76B9719D911017C592");
        }

        [Fact]
        public void ComputeHmacSha256_ShouldMatchKnownValue() {
            // RFC 4231 test case 2: key = "Jefe", data = "what do ya want for nothing?"
            Hasher.ComputeHmacSha256("what do ya want for nothing?", "Jefe")
                .ShouldBe("5BDCC146BF60754E6A042426089575C75A003F089D2739839DEC58B964EC3843");
        }

        [Fact]
        public void Extensions_ShouldMatchStaticMethods() {
            "hello".ToSha512().ShouldBe(Hasher.ComputeSha512Hash("hello"));
            "hello".ToMd5().ShouldBe(Hasher.ComputeMd5Hash("hello"));
            "hello".ToHmacSha256("key").ShouldBe(Hasher.ComputeHmacSha256("hello", "key"));
            "hello".ToHmacSha512("key").ShouldBe(Hasher.ComputeHmacSha512("hello", "key"));
        }
    }
}