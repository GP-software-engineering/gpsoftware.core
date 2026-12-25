using System;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace GPSoftware.Core.Crypto {

    /// <summary>
    ///     Provides helpers to hash and verify passwords using PBKDF2 with HMAC-SHA256.
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         <see cref="Hash(string, int, int, int)"/> returns a self-contained string in the format
    ///         <c>"{iterations}.{saltBase64}.{hashBase64}"</c>: the iteration count and the random salt travel with the
    ///         hash, so <see cref="Verify(string, string)"/> does not need any external configuration.
    ///     </para>
    ///     <para>
    ///         The derived key is computed with PBKDF2-HMAC-SHA256 on every target framework. On .NET 6+ the
    ///         implementation uses the BCL <c>Rfc2898DeriveBytes.Pbkdf2</c>; on .NET Standard 2.0 (where that API is
    ///         not available) RFC 2898 is implemented manually on top of <see cref="HMACSHA256"/>, producing
    ///         byte-for-byte identical results.
    ///     </para>
    /// </remarks>
    public static class PasswordHasher {

        /// <summary>Default number of PBKDF2 iterations.</summary>
        public const int DefaultIterations = 100_000;

        /// <summary>Default salt size, in bytes.</summary>
        public const int DefaultSaltSize = 16;

        /// <summary>Default derived key size, in bytes.</summary>
        public const int DefaultKeySize = 32;

        private const char FieldSeparator = '.';

        /// <summary>
        ///     Hashes the given password using the default parameters (100.000 iterations, 16-byte salt, 32-byte key).
        /// </summary>
        /// <param name="password">The plain-text password to hash.</param>
        /// <returns>The self-contained hash string (iterations, salt and hash).</returns>
        public static string Hash(string password) {
            return Hash(password, DefaultIterations, DefaultSaltSize, DefaultKeySize);
        }

        /// <summary>
        ///     Hashes the given password with a random salt and the specified parameters.
        /// </summary>
        /// <param name="password">The plain-text password to hash.</param>
        /// <param name="iterations">The number of PBKDF2 iterations. Must be greater than zero.</param>
        /// <param name="saltSize">The salt size in bytes. Must be greater than zero.</param>
        /// <param name="keySize">The derived key size in bytes. Must be greater than zero.</param>
        /// <returns>The self-contained hash string in the format <c>"{iterations}.{saltBase64}.{hashBase64}"</c>.</returns>
        public static string Hash(string password, int iterations, int saltSize = DefaultSaltSize, int keySize = DefaultKeySize) {
            if (password is null) throw new ArgumentNullException(nameof(password));
            if (iterations <= 0) throw new ArgumentOutOfRangeException(nameof(iterations), "Iterations must be greater than zero.");
            if (saltSize <= 0) throw new ArgumentOutOfRangeException(nameof(saltSize), "Salt size must be greater than zero.");
            if (keySize <= 0) throw new ArgumentOutOfRangeException(nameof(keySize), "Key size must be greater than zero.");

            byte[] salt = new byte[saltSize];
            using (var rng = RandomNumberGenerator.Create()) {
                rng.GetBytes(salt);
            }

            byte[] hash = DeriveKey(password, salt, iterations, keySize);

            return string.Join(
                FieldSeparator.ToString(),
                iterations.ToString(CultureInfo.InvariantCulture),
                Convert.ToBase64String(salt),
                Convert.ToBase64String(hash));
        }

        /// <summary>
        ///     Verifies a plain-text password against a hash produced by <see cref="Hash(string, int, int, int)"/>.
        /// </summary>
        /// <param name="password">The plain-text password to check.</param>
        /// <param name="passwordHash">The self-contained hash string previously produced by this class.</param>
        /// <returns>True when the password matches the hash; otherwise, false.</returns>
        public static bool Verify(string password, string passwordHash) {
            if (password is null) throw new ArgumentNullException(nameof(password));
            if (string.IsNullOrWhiteSpace(passwordHash)) return false;

            string[] parts = passwordHash.Split(FieldSeparator);
            if (parts.Length != 3) return false;

            if (!int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int iterations) || iterations <= 0) {
                return false;
            }

            byte[] salt;
            byte[] expectedHash;
            try {
                salt = Convert.FromBase64String(parts[1]);
                expectedHash = Convert.FromBase64String(parts[2]);
            }
            catch (FormatException) {
                return false;
            }

            if (salt.Length == 0 || expectedHash.Length == 0) return false;

            byte[] actualHash = DeriveKey(password, salt, iterations, expectedHash.Length);
            return FixedTimeEquals(actualHash, expectedHash);
        }

        private static byte[] DeriveKey(string password, byte[] salt, int iterations, int keySize) {
            byte[] passwordBytes = Encoding.UTF8.GetBytes(password);

#if NET6_0_OR_GREATER
            return Rfc2898DeriveBytes.Pbkdf2(passwordBytes, salt, iterations, HashAlgorithmName.SHA256, keySize);
#else
            // .NET Standard 2.0 does not expose PBKDF2-HMAC-SHA256, so implement RFC 2898 on top of HMACSHA256.
            const int hashLength = 32; // SHA-256 output size in bytes
            int blockCount = (keySize + hashLength - 1) / hashLength;

            using (var hmac = new HMACSHA256(passwordBytes)) {
                byte[] derivedKey = new byte[keySize];
                byte[] saltAndBlock = new byte[salt.Length + 4];
                Buffer.BlockCopy(salt, 0, saltAndBlock, 0, salt.Length);

                for (int block = 1; block <= blockCount; block++) {
                    saltAndBlock[salt.Length] = (byte)(block >> 24);
                    saltAndBlock[salt.Length + 1] = (byte)(block >> 16);
                    saltAndBlock[salt.Length + 2] = (byte)(block >> 8);
                    saltAndBlock[salt.Length + 3] = (byte)block;

                    byte[] u = hmac.ComputeHash(saltAndBlock);
                    byte[] t = (byte[])u.Clone();

                    for (int i = 1; i < iterations; i++) {
                        u = hmac.ComputeHash(u);
                        for (int j = 0; j < t.Length; j++) {
                            t[j] ^= u[j];
                        }
                    }

                    int offset = (block - 1) * hashLength;
                    int copyLength = Math.Min(hashLength, keySize - offset);
                    Buffer.BlockCopy(t, 0, derivedKey, offset, copyLength);
                }

                return derivedKey;
            }
#endif
        }

        private static bool FixedTimeEquals(byte[] left, byte[] right) {
#if NET6_0_OR_GREATER
            return CryptographicOperations.FixedTimeEquals(left, right);
#else
            if (left.Length != right.Length) return false;

            int difference = 0;
            for (int i = 0; i < left.Length; i++) {
                difference |= left[i] ^ right[i];
            }
            return difference == 0;
#endif
        }
    }
}