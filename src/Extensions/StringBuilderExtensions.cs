using System;
using System.Collections.Generic;
using System.Text;

namespace GPSoftware.Core.Extensions {

    /// <summary>
    ///     Extension methods for <see cref="StringBuilder"/>.
    /// </summary>
    public static class StringBuilderExtensions {

        /// <summary>
        ///     Appends a formatted string followed by the default line terminator.
        /// </summary>
        /// <param name="sb">The target <see cref="StringBuilder"/>.</param>
        /// <param name="format">A composite format string.</param>
        /// <param name="args">The objects to format.</param>
        /// <returns>The same <see cref="StringBuilder"/> instance, to allow fluent chaining.</returns>
        public static StringBuilder AppendFormatLine(this StringBuilder sb, string format, params object[] args) {
            if (sb is null) throw new ArgumentNullException(nameof(sb));
            return sb.AppendFormat(format, args).AppendLine();
        }

        /// <summary>
        ///     Appends the given value only when the condition is true.
        /// </summary>
        /// <param name="sb">The target <see cref="StringBuilder"/>.</param>
        /// <param name="condition">Whether the value must be appended.</param>
        /// <param name="value">The value to append when <paramref name="condition"/> is true.</param>
        /// <returns>The same <see cref="StringBuilder"/> instance, to allow fluent chaining.</returns>
        public static StringBuilder AppendIf(this StringBuilder sb, bool condition, string value) {
            if (sb is null) throw new ArgumentNullException(nameof(sb));
            return condition ? sb.Append(value) : sb;
        }

        /// <summary>
        ///     Appends the string produced by the factory only when the condition is true.
        ///     The factory is evaluated lazily, only when <paramref name="condition"/> is true.
        /// </summary>
        /// <param name="sb">The target <see cref="StringBuilder"/>.</param>
        /// <param name="condition">Whether the value must be appended.</param>
        /// <param name="valueFactory">The factory that produces the value to append.</param>
        /// <returns>The same <see cref="StringBuilder"/> instance, to allow fluent chaining.</returns>
        public static StringBuilder AppendIf(this StringBuilder sb, bool condition, Func<string> valueFactory) {
            if (sb is null) throw new ArgumentNullException(nameof(sb));
            if (condition && valueFactory is not null) sb.Append(valueFactory());
            return sb;
        }

        /// <summary>
        ///     Appends each of the given lines, each followed by the default line terminator.
        /// </summary>
        /// <param name="sb">The target <see cref="StringBuilder"/>.</param>
        /// <param name="lines">The lines to append. A null collection leaves the builder unchanged.</param>
        /// <returns>The same <see cref="StringBuilder"/> instance, to allow fluent chaining.</returns>
        public static StringBuilder AppendLine(this StringBuilder sb, IEnumerable<string> lines) {
            if (sb is null) throw new ArgumentNullException(nameof(sb));
            if (lines is null) return sb;
            foreach (string line in lines) {
                sb.AppendLine(line);
            }
            return sb;
        }
    }
}