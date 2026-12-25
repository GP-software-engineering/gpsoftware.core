using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace GPSoftware.Core.Extensions {

    /// <summary>
    ///     Extension methods for <see cref="Stream"/>.
    /// </summary>
    public static class StreamExtensions {

        /// <summary>
        ///     Reads the entire content of the stream (from its current position) into a byte array.
        /// </summary>
        public static byte[] ReadAllBytes(this Stream stream) {
            if (stream is null) throw new ArgumentNullException(nameof(stream));

            using (var memoryStream = new MemoryStream()) {
                stream.CopyTo(memoryStream);
                return memoryStream.ToArray();
            }
        }

        /// <summary>
        ///     Asynchronously reads the entire content of the stream (from its current position) into a byte array.
        /// </summary>
        public static async Task<byte[]> ReadAllBytesAsync(this Stream stream) {
            if (stream is null) throw new ArgumentNullException(nameof(stream));

            using (var memoryStream = new MemoryStream()) {
                await stream.CopyToAsync(memoryStream).ConfigureAwait(false);
                return memoryStream.ToArray();
            }
        }

        /// <summary>
        ///     Reads the entire content of the stream as text using the given encoding (UTF-8 by default).
        /// </summary>
        public static string ReadAllText(this Stream stream, Encoding? encoding = null) {
            byte[] bytes = stream.ReadAllBytes();
            return (encoding ?? Encoding.UTF8).GetString(bytes);
        }

        /// <summary>
        ///     Asynchronously reads the entire content of the stream as text using the given encoding (UTF-8 by default).
        /// </summary>
        public static async Task<string> ReadAllTextAsync(this Stream stream, Encoding? encoding = null) {
            byte[] bytes = await stream.ReadAllBytesAsync().ConfigureAwait(false);
            return (encoding ?? Encoding.UTF8).GetString(bytes);
        }
    }
}