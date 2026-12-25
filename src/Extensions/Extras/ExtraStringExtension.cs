using System.Globalization;

namespace GPSoftware.Core.Extensions.Extras {

    /// <summary>
    ///     Provides extra string extension methods for common checks and conversions.
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         These extensions live in a dedicated, opt-in namespace (<c>GPSoftware.Core.Extensions.Extras</c>) on
    ///         purpose: their names (<c>IsNullOrEmpty</c>, <c>IsNotNullOrWhiteSpace</c>, <c>ToInt</c>, <c>ToDecimal</c>, …)
    ///         are very common and would otherwise clash with same-named extension methods from other libraries.
    ///         Add <c>using GPSoftware.Core.Extensions.Extras;</c> only where you actually need them.
    ///     </para>
    ///     <para>
    ///         Conversion methods return an optional default value when parsing fails. Decimal, double and float
    ///         conversions try the current culture before the invariant culture.
    ///     </para>
    /// </remarks>
    public static class ExtraStringExtension {

        // =========================================================================
        // NULL / EMPTY / WHITESPACE CHECKS
        // =========================================================================

        /// <summary>Returns true when the string is null or empty.</summary>
        public static bool IsNullOrEmpty(this string? value) => string.IsNullOrEmpty(value);

        /// <summary>Returns true when the string is not null and not empty.</summary>
        public static bool IsNotNullOrEmpty(this string? value) => !string.IsNullOrEmpty(value);

        /// <summary>Returns true when the string is null, empty or made only of white-space characters.</summary>
        public static bool IsNullOrWhiteSpace(this string? value) => string.IsNullOrWhiteSpace(value);

        /// <summary>Returns true when the string is not null, not empty and not made only of white-space characters.</summary>
        public static bool IsNotNullOrWhiteSpace(this string? value) => !string.IsNullOrWhiteSpace(value);

        // =========================================================================
        // CONVERSIONS (with fallback default values)
        // =========================================================================

        /// <summary>Converts the string to an <see cref="int"/>, returning <paramref name="defaultValue"/> when the value is not valid.</summary>
        public static int ToInt(this string? value, int defaultValue = 0)
            => int.TryParse(value, NumberStyles.Integer, CultureInfo.CurrentCulture, out int result) ? result : defaultValue;

        /// <summary>Converts the string to a <see cref="long"/>, returning <paramref name="defaultValue"/> when the value is not valid.</summary>
        public static long ToLong(this string? value, long defaultValue = 0L)
            => long.TryParse(value, NumberStyles.Integer, CultureInfo.CurrentCulture, out long result) ? result : defaultValue;

        /// <summary>Converts the string to a <see cref="short"/>, returning <paramref name="defaultValue"/> when the value is not valid.</summary>
        public static short ToShort(this string? value, short defaultValue = 0)
            => short.TryParse(value, NumberStyles.Integer, CultureInfo.CurrentCulture, out short result) ? result : defaultValue;

        /// <summary>
        ///     Converts the string to a <see cref="decimal"/>, returning <paramref name="defaultValue"/> when the value is not valid.
        ///     The current culture is tried first, then the invariant culture.
        /// </summary>
        public static decimal ToDecimal(this string? value, decimal defaultValue = 0m) {
            if (decimal.TryParse(value, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal result)) return result;
            return decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out result) ? result : defaultValue;
        }

        /// <summary>
        ///     Converts the string to a <see cref="double"/>, returning <paramref name="defaultValue"/> when the value is not valid.
        ///     The current culture is tried first, then the invariant culture.
        /// </summary>
        public static double ToDouble(this string? value, double defaultValue = 0d) {
            if (double.TryParse(value, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out double result)) return result;
            return double.TryParse(value, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out result) ? result : defaultValue;
        }

        /// <summary>
        ///     Converts the string to a <see cref="float"/>, returning <paramref name="defaultValue"/> when the value is not valid.
        ///     The current culture is tried first, then the invariant culture.
        /// </summary>
        public static float ToFloat(this string? value, float defaultValue = 0f) {
            if (float.TryParse(value, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out float result)) return result;
            return float.TryParse(value, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out result) ? result : defaultValue;
        }

        /// <summary>Converts the string to a <see cref="bool"/>, returning <paramref name="defaultValue"/> when the value is not valid.</summary>
        public static bool ToBool(this string? value, bool defaultValue = false)
            => bool.TryParse(value, out bool result) ? result : defaultValue;
    }
}