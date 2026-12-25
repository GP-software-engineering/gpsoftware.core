using System;
using System.Security.Cryptography;

namespace GPSoftware.Core.Crypto {

    /// <summary>
    ///     Generates cryptographically strong random strings (e.g. for tokens, nonces or temporary passwords).
    /// </summary>
    public static class RandomStringGenerator {

        /// <summary>Lower-case letters, upper-case letters and digits.</summary>
        public const string Alphanumeric = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

        /// <summary>Digits 0-9.</summary>
        public const string Digits = "0123456789";

        /// <summary>Upper-case letters A-Z.</summary>
        public const string UpperCase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        /// <summary>Lower-case letters a-z.</summary>
        public const string LowerCase = "abcdefghijklmnopqrstuvwxyz";

        /// <summary>
        ///     Generates a random string of the given length using the given alphabet, backed by a cryptographically
        ///     secure random number generator with rejection sampling (no modulo bias).
        /// </summary>
        /// <param name="length">The length of the string to generate.</param>
        /// <param name="alphabet">The characters to pick from. Must contain between 1 and 256 distinct characters.</param>
        /// <returns>The generated random string.</returns>
        public static string Generate(int length, string alphabet = Alphanumeric) {
            if (length < 0) throw new ArgumentOutOfRangeException(nameof(length), "Length cannot be negative.");
            if (alphabet is null) throw new ArgumentNullException(nameof(alphabet));
            if (alphabet.Length == 0) throw new ArgumentException("The alphabet cannot be empty.", nameof(alphabet));
            if (alphabet.Length > 256) throw new ArgumentException("The alphabet cannot contain more than 256 characters.", nameof(alphabet));
            if (length == 0) return string.Empty;

            char[] result = new char[length];
            int limit = 256 - (256 % alphabet.Length); // discard bytes >= limit to avoid modulo bias
            int bufferSize = Math.Min(Math.Max(16, length), 4096);
            byte[] buffer = new byte[bufferSize];
            int filled = 0;

            using (var rng = RandomNumberGenerator.Create()) {
                while (filled < length) {
                    rng.GetBytes(buffer);
                    for (int i = 0; i < bufferSize && filled < length; i++) {
                        if (buffer[i] < limit) {
                            result[filled++] = alphabet[buffer[i] % alphabet.Length];
                        }
                    }
                }
            }

            return new string(result);
        }

        /// <summary>Generates a random numeric string (digits only) of the given length.</summary>
        public static string GenerateNumeric(int length) => Generate(length, Digits);
    }
}