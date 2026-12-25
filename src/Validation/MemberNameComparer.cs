using System.Collections.Generic;

namespace GPSoftware.Core.Validation {

    /// <summary>
    ///     Compares member names ignoring an optional leading path prefix, so that
    ///     <c>"Name"</c> and <c>"Customer.Name"</c> are considered the same member.
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         Both <see cref="Equals(string?, string?)"/> and <see cref="GetHashCode(string)"/> are computed on the
    ///         segment after the last dot (e.g. the <c>Name</c> part of <c>Customer.Name</c>), so the equality is
    ///         symmetric and consistent with the hash code. This makes the comparer safe to use with
    ///         <see cref="HashSet{T}"/> and <see cref="Dictionary{TKey, TValue}"/>.
    ///     </para>
    ///     <para>See issue on ABP: <see href="https://github.com/aspnetboilerplate/aspnetboilerplate/issues/1946"/>.</para>
    /// </remarks>
    public class MemberNameComparer : IEqualityComparer<string> {

        /// <summary>Static instance for performance)</summary>
        public static readonly MemberNameComparer Default = new MemberNameComparer();

        /// <summary>
        ///     Returns true when both names refer to the same member (comparing only the segment after the last dot).
        /// </summary>
        public virtual bool Equals(string? x, string? y) {
            if (ReferenceEquals(x, y)) return true;
            if (x is null || y is null) return false;
            return string.Equals(GetEffectiveName(x), GetEffectiveName(y), System.StringComparison.Ordinal);
        }

        /// <summary>
        ///     Returns a hash code based on the segment after the last dot, consistent with <see cref="Equals(string?, string?)"/>.
        /// </summary>
        public virtual int GetHashCode(string x) {
            if (x is null) return 0;
            return GetEffectiveName(x).GetHashCode();
        }

        /// <summary>
        ///     Returns the portion of <paramref name="name"/> following the last dot, or the whole name when no dot is present.
        /// </summary>
        private static string GetEffectiveName(string name) {
            int lastDot = name.LastIndexOf('.');
            return lastDot >= 0 && lastDot < name.Length - 1 ? name.Substring(lastDot + 1) : name;
        }
    }
}
