using System;

namespace GPSoftware.Core.Time {

    /// <summary>
    ///     Abstraction over the system clock, useful to make time-dependent code testable.
    /// </summary>
    public interface IClock {

        /// <summary>Gets the current local date and time.</summary>
        DateTime Now { get; }

        /// <summary>Gets the current UTC date and time.</summary>
        DateTime UtcNow { get; }

        /// <summary>Gets the current local date and time with offset.</summary>
        DateTimeOffset NowOffset { get; }

        /// <summary>Gets the current UTC date and time with offset.</summary>
        DateTimeOffset UtcNowOffset { get; }

#if NET6_0_OR_GREATER
        /// <summary>Gets the current local date.</summary>
        DateOnly Today { get; }
#endif
    }

    /// <summary>
    ///     Default <see cref="IClock"/> implementation backed by the system clock.
    /// </summary>
    public sealed class SystemClock : IClock {

        /// <summary>Shared instance of the <see cref="SystemClock"/>.</summary>
        public static SystemClock Instance { get; } = new SystemClock();

        private SystemClock() { }

        /// <inheritdoc />
        public DateTime Now => DateTime.Now;

        /// <inheritdoc />
        public DateTime UtcNow => DateTime.UtcNow;

        /// <inheritdoc />
        public DateTimeOffset NowOffset => DateTimeOffset.Now;

        /// <inheritdoc />
        public DateTimeOffset UtcNowOffset => DateTimeOffset.UtcNow;

#if NET6_0_OR_GREATER
        /// <inheritdoc />
        public DateOnly Today => DateOnly.FromDateTime(DateTime.Today);
#endif
    }
}