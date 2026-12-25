using System.Text;
using GPSoftware.Core.Extensions;

namespace GPSoftware.core.Tests.Extensions {

    public class StreamExtensions_Tests {

        [Fact]
        public void ReadAllBytes_ShouldReturnStreamContent() {
            byte[] data = { 1, 2, 3, 4 };
            using var stream = new MemoryStream(data);

            stream.ReadAllBytes().ShouldBe(data);
        }

        [Fact]
        public void ReadAllText_ShouldUseUtf8ByDefault() {
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes("héllo"));

            stream.ReadAllText().ShouldBe("héllo");
        }

        [Fact]
        public async Task ReadAllTextAsync_ShouldReturnContent() {
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes("async text"));

            (await stream.ReadAllTextAsync()).ShouldBe("async text");
        }

        [Fact]
        public void Methods_ShouldThrow_WhenStreamIsNull() {
            Stream stream = null!;
            Should.Throw<ArgumentNullException>(() => stream.ReadAllBytes());
            Should.Throw<ArgumentNullException>(() => stream.ReadAllText());
        }
    }
}