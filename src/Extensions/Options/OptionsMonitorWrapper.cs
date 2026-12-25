using System;
using Microsoft.Extensions.Options;

namespace GPSoftware.Core.Extensions.Options {

    /// <summary>
    ///     <see cref="IOptionsMonitor{TOptions}"/> wrapper that exposes a fixed options instance without change notifications.
    /// </summary>
    /// <remarks>
    ///     This implementation does not support change notifications: <c>OnChange</c> returns a no-op disposable and never
    ///     invokes the listener.
    /// </remarks>
    /// <typeparam name="TOptions">The type of options being monitored.</typeparam>
    public class OptionsMonitorWrapper<TOptions> : IOptionsMonitor<TOptions> where TOptions : class, new() {

        private sealed class NoopDisposable : IDisposable {
            public static readonly NoopDisposable Instance = new NoopDisposable();
            public void Dispose() { }
        }

        public OptionsMonitorWrapper(TOptions options) {
            CurrentValue = options;
        }

        /// <inheritdoc />
        public TOptions CurrentValue { get; }

        /// <inheritdoc />
        public TOptions Get(string? name) => CurrentValue;

        /// <inheritdoc />
        public IDisposable OnChange(Action<TOptions, string> listener) => NoopDisposable.Instance;
    }
}
