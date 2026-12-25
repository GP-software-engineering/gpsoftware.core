using System;
using System.Globalization;

namespace GPSoftware.Core.Extensions {

    /// <summary>
    ///     Extension methods for numeric types.
    /// </summary>
    public static class NumberExtensions {

        private static readonly string[] s_fileSizeUnits = { "B", "KB", "MB", "GB", "TB", "PB", "EB" };

        /// <summary>
        ///     Formats a byte count as a human-readable file size (e.g. 1536 -> "1.50 KB").
        /// </summary>
        /// <param name="bytes">The number of bytes. Must be non-negative.</param>
        /// <param name="decimals">The number of decimal digits to show (ignored for plain bytes).</param>
        /// <param name="provider">The format provider; defaults to the current culture.</param>
        public static string ToFileSize(this long bytes, int decimals = 2, IFormatProvider? provider = null) {
            if (bytes < 0) throw new ArgumentOutOfRangeException(nameof(bytes), "Byte count cannot be negative.");
            if (decimals < 0) throw new ArgumentOutOfRangeException(nameof(decimals), "Decimals cannot be negative.");

            double size = bytes;
            int unit = 0;
            while (size >= 1024d && unit < s_fileSizeUnits.Length - 1) {
                size /= 1024d;
                unit++;
            }

            string format = "F" + (unit == 0 ? 0 : decimals).ToString(CultureInfo.InvariantCulture);
            return size.ToString(format, provider ?? CultureInfo.CurrentCulture) + " " + s_fileSizeUnits[unit];
        }

        /// <summary>
        ///     Formats a byte count as a human-readable file size (e.g. 1536 -> "1.50 KB").
        /// </summary>
        public static string ToFileSize(this int bytes, int decimals = 2, IFormatProvider? provider = null) {
            return ((long)bytes).ToFileSize(decimals, provider);
        }

        /// <summary>
        ///     Clamps the value into the inclusive range [<paramref name="min"/>, <paramref name="max"/>].
        /// </summary>
        public static T Clamp<T>(this T value, T min, T max) where T : IComparable<T> {
            if (min.CompareTo(max) > 0) {
                throw new ArgumentOutOfRangeException(nameof(min), "The minimum value cannot be greater than the maximum value.");
            }
            if (value.CompareTo(min) < 0) return min;
            if (value.CompareTo(max) > 0) return max;
            return value;
        }
    }
}