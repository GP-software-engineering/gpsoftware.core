using System.Net.Http;
using GPSoftware.Core.Extensions.Net;

namespace GPSoftware.Core.Tests.Extensions.Net {

    public class HttpRequestExtension_Tests {

        [Fact]
        public void GetRootUrl_ForHttpRequestMessage_ShouldReturnAuthority() {
            var request = new HttpRequestMessage(HttpMethod.Get, "https://example.com:8443/path/page?x=1");

            request.GetRootUrl().ShouldBe("https://example.com:8443");
        }

        [Fact]
        public void GetCanonicalUrl_ForHttpRequestMessage_ShouldNormalizePath() {
            var request = new HttpRequestMessage(HttpMethod.Get, "https://Example.com/Index");

            request.GetCanonicalUrl().ShouldBe("https://example.com");
        }

        [Fact]
        public void GetRootUrl_ForRelativeUri_ShouldReturnEmpty() {
            var request = new HttpRequestMessage(HttpMethod.Get, new Uri("/path", UriKind.Relative));

            request.GetRootUrl().ShouldBeEmpty();
        }

        [Fact]
        public void HasDoNotTrackHeader_ShouldDetectDntHeader() {
            var request = new HttpRequestMessage();
            request.Headers.TryAddWithoutValidation("DNT", "1");

            request.HasDoNotTrackHeader().ShouldBeTrue();
        }

        [Fact]
        public void IsSearchCrawler_ShouldDetectGooglebotInUserAgent() {
            var bot = new HttpRequestMessage();
            bot.Headers.TryAddWithoutValidation("User-Agent", "Mozilla/5.0 (compatible; Googlebot/2.1; +http://www.google.com/bot.html)");
            bot.IsSearchCrawler().ShouldBeTrue();

            var human = new HttpRequestMessage();
            human.Headers.TryAddWithoutValidation("User-Agent", "Mozilla/5.0 (Windows NT 10.0)");
            human.IsSearchCrawler().ShouldBeFalse();
        }
    }
}