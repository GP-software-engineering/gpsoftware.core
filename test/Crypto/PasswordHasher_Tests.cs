using GPSoftware.Core.Crypto;

namespace GPSoftware.Core.Tests.Crypto {

    public class PasswordHasher_Tests {

        [Fact]
        public void Hash_ShouldProduceVerifiableHash() {
            const string password = "P@ssw0rd!";
            string hash = PasswordHasher.Hash(password);

            hash.ShouldNotBeNullOrWhiteSpace();
            PasswordHasher.Verify(password, hash).ShouldBeTrue();
        }

        [Fact]
        public void Hash_ShouldUseRandomSalt_SoSameInputProducesDifferentHashes() {
            const string password = "same-password";
            string hash1 = PasswordHasher.Hash(password);
            string hash2 = PasswordHasher.Hash(password);

            hash1.ShouldNotBe(hash2);
            PasswordHasher.Verify(password, hash1).ShouldBeTrue();
            PasswordHasher.Verify(password, hash2).ShouldBeTrue();
        }

        [Fact]
        public void Verify_ShouldReturnFalse_ForWrongPassword() {
            string hash = PasswordHasher.Hash("correct");
            PasswordHasher.Verify("wrong", hash).ShouldBeFalse();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("not-a-valid-hash")]
        [InlineData("1000.invalidbase64.invalidbase64")]
        [InlineData("abc.c2FsdA==.aGFzaA==")]
        [InlineData("0.c2FsdA==.aGFzaA==")]
        public void Verify_ShouldReturnFalse_ForMalformedHash(string? malformed) {
            PasswordHasher.Verify("whatever", malformed!).ShouldBeFalse();
        }

        [Fact]
        public void Hash_ShouldRespectCustomParameters() {
            string hash = PasswordHasher.Hash("pwd", iterations: 1000, saltSize: 8, keySize: 16);

            string[] parts = hash.Split('.');
            parts.Length.ShouldBe(3);
            parts[0].ShouldBe("1000");

            PasswordHasher.Verify("pwd", hash).ShouldBeTrue();
        }

        [Fact]
        public void Hash_ShouldStartWithDefaultIterations() {
            string hash = PasswordHasher.Hash("pwd");
            hash.Split('.').Length.ShouldBe(3);
            hash.StartsWith(PasswordHasher.DefaultIterations.ToString()).ShouldBeTrue();
        }

        [Fact]
        public void Hash_ShouldThrow_ForInvalidArguments() {
            Should.Throw<ArgumentNullException>(() => PasswordHasher.Hash(null!));
            Should.Throw<ArgumentOutOfRangeException>(() => PasswordHasher.Hash("pwd", iterations: 0));
            Should.Throw<ArgumentOutOfRangeException>(() => PasswordHasher.Hash("pwd", iterations: 10, saltSize: 0));
            Should.Throw<ArgumentOutOfRangeException>(() => PasswordHasher.Hash("pwd", iterations: 10, keySize: 0));
        }

        [Fact]
        public void Verify_ShouldThrow_WhenPasswordIsNull() {
            Should.Throw<ArgumentNullException>(() => PasswordHasher.Verify(null!, "any"));
        }
    }
}