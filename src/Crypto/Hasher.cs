using System;
using System.Security.Cryptography;
using System.Text;

namespace GPSoftware.Core.Crypto {

    /// <summary>
    ///     Provides helper methods and extensions for computing hashes.
    /// </summary>
    public static class Hasher {

        /// <summary>
        ///     Compute a SHA 1 hash onto a string.
        ///     Warning: SHA1 is not considered secure against collision attacks. Use SHA256 where possible.
        /// </summary>
        public static string ComputeSha1Hash(string rawData) {
            if (string.IsNullOrEmpty(rawData)) return string.Empty;

            byte[] sourceBytes = Encoding.UTF8.GetBytes(rawData);

#if NET6_0_OR_GREATER
        byte[] hashBytes = SHA1.HashData(sourceBytes);
        return Convert.ToHexString(hashBytes); // Returns uppercase hex
#else
            // Legacy .NET Standard 2.0
            using (var sha = SHA1.Create()) {
                byte[] hashBytes = sha.ComputeHash(sourceBytes);
                return BitConverter.ToString(hashBytes).Replace("-", "");
            }
#endif
        }

        /// <summary>
        ///     Compute a SHA 256 hash onto a string.
        /// </summary>
        public static string ComputeSha256Hash(string rawData) {
            if (string.IsNullOrEmpty(rawData)) return string.Empty;

            byte[] sourceBytes = Encoding.UTF8.GetBytes(rawData);

#if NET6_0_OR_GREATER
        // Modern .NET: Use static HashData for zero-allocation efficiency
        byte[] hashBytes = SHA256.HashData(sourceBytes);
        return Convert.ToHexString(hashBytes); // Returns uppercase hex
#else
            // Legacy .NET Standard 2.0
            using (var sha = SHA256.Create()) {
                byte[] hashBytes = sha.ComputeHash(sourceBytes);
                return BitConverter.ToString(hashBytes).Replace("-", "");
            }
#endif
        }


        /// <summary>
        ///     Compute a SHA 512 hash onto a string.
        /// </summary>
        public static string ComputeSha512Hash(string rawData) {
            if (string.IsNullOrEmpty(rawData)) return string.Empty;

#if NET6_0_OR_GREATER
            return ToHex(SHA512.HashData(Encoding.UTF8.GetBytes(rawData)));
#else
            using (var sha = SHA512.Create()) {
                return ToHex(sha.ComputeHash(Encoding.UTF8.GetBytes(rawData)));
            }
#endif
        }

        /// <summary>
        ///     Compute an MD5 hash onto a string.
        ///     Warning: MD5 is cryptographically broken; use it only for non-security checksums.
        /// </summary>
        public static string ComputeMd5Hash(string rawData) {
            if (string.IsNullOrEmpty(rawData)) return string.Empty;

#if NET6_0_OR_GREATER
            return ToHex(MD5.HashData(Encoding.UTF8.GetBytes(rawData)));
#else
            using (var md5 = MD5.Create()) {
                return ToHex(md5.ComputeHash(Encoding.UTF8.GetBytes(rawData)));
            }
#endif
        }

        /// <summary>
        ///     Compute an HMAC-SHA256 of the given string using the specified key.
        /// </summary>
        public static string ComputeHmacSha256(string rawData, string key) {
            if (rawData is null) throw new ArgumentNullException(nameof(rawData));
            if (key is null) throw new ArgumentNullException(nameof(key));

            byte[] keyBytes = Encoding.UTF8.GetBytes(key);
            byte[] dataBytes = Encoding.UTF8.GetBytes(rawData);

#if NET6_0_OR_GREATER
            return ToHex(HMACSHA256.HashData(keyBytes, dataBytes));
#else
            using (var hmac = new HMACSHA256(keyBytes)) {
                return ToHex(hmac.ComputeHash(dataBytes));
            }
#endif
        }

        /// <summary>
        ///     Compute an HMAC-SHA512 of the given string using the specified key.
        /// </summary>
        public static string ComputeHmacSha512(string rawData, string key) {
            if (rawData is null) throw new ArgumentNullException(nameof(rawData));
            if (key is null) throw new ArgumentNullException(nameof(key));

            byte[] keyBytes = Encoding.UTF8.GetBytes(key);
            byte[] dataBytes = Encoding.UTF8.GetBytes(rawData);

#if NET6_0_OR_GREATER
            return ToHex(HMACSHA512.HashData(keyBytes, dataBytes));
#else
            using (var hmac = new HMACSHA512(keyBytes)) {
                return ToHex(hmac.ComputeHash(dataBytes));
            }
#endif
        }

        /// <summary>Converts a hash byte array to an upper-case hexadecimal string.</summary>
        private static string ToHex(byte[] bytes) {
#if NET6_0_OR_GREATER
            return Convert.ToHexString(bytes);
#else
            return BitConverter.ToString(bytes).Replace("-", string.Empty);
#endif
        }

        #region Extensions

        /// <summary>
        ///     Extension method to compute SHA256 hash directly on a string.
        /// </summary>
        public static string ToSha256(this string rawData) {
            return ComputeSha256Hash(rawData);
        }

        /// <summary>
        ///     Extension method to compute SHA1 hash directly on a string.
        /// </summary>
        public static string ToSha1(this string rawData) {
            return ComputeSha1Hash(rawData);
        }

        /// <summary>
        ///     Extension method to compute SHA512 hash directly on a string.
        /// </summary>
        public static string ToSha512(this string rawData) {
            return ComputeSha512Hash(rawData);
        }

        /// <summary>
        ///     Extension method to compute MD5 hash directly on a string.
        /// </summary>
        public static string ToMd5(this string rawData) {
            return ComputeMd5Hash(rawData);
        }

        /// <summary>
        ///     Extension method to compute an HMAC-SHA256 directly on a string.
        /// </summary>
        public static string ToHmacSha256(this string rawData, string key) {
            return ComputeHmacSha256(rawData, key);
        }

        /// <summary>
        ///     Extension method to compute an HMAC-SHA512 directly on a string.
        /// </summary>
        public static string ToHmacSha512(this string rawData, string key) {
            return ComputeHmacSha512(rawData, key);
        }

        #endregion
    }
}
