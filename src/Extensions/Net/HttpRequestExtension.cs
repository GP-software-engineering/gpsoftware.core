using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using GPSoftware.Core.Extensions;

namespace GPSoftware.Core.Extensions.Net {

    public static class HttpRequestExtension {

        public const string CONSENT_COOKIE_NAME = "cookieConsent";

        /// <summary>
        ///     Get root url (Host Name + Port No)
        ///     (see "https://stackoverflow.com/questions/2142910/whats-the-difference-between-uri-host-and-uri-authority")
        /// </summary>
        public static string GetRootUrl(this Uri uri) {
            return uri.GetLeftPart(UriPartial.Authority);
        }

        /// <summary>
        ///     Get root url (Host Name + Port No)
        ///     <see cref="https://stackoverflow.com/questions/2142910/whats-the-difference-between-uri-host-and-uri-authority"/>
        /// </summary>
        public static string GetRootUrl(this WebRequest request) {
            return request.RequestUri.GetRootUrl();
        }

        /// <summary>
        ///     Get the canonical Url (see "https://sitechecker.pro/it/canonical-url/")
        /// </summary>
        public static string GetCanonicalUrl(this Uri uri) {
            var canonical = string.Format("{0}://{1}{2}", uri.Scheme, uri.Host, uri.AbsolutePath).ToLower();
            if (canonical.Count('/') > 3) canonical = canonical.TrimEnd('/');
            if (canonical.EndsWith("/index")) canonical = canonical.Substring(0, canonical.Length - 6);
            return canonical;
        }

        /// <summary>
        ///     Get the canonical Url (<see cref="https://sitechecker.pro/it/canonical-url/"/>)
        /// </summary>
        public static string GetCanonicalUrl(this WebRequest request) {
            return request.RequestUri.GetCanonicalUrl();
        }

        /// <summary>
        ///     Check current browser's request has the do not track request
        /// </summary>
        public static bool HasDoNotTrackHeader(this WebRequest request) {
            // check the Do Not Track header value, this can have the value "0" or "1"
            string? dnt = request.Headers.Get("DNT");
            return !string.IsNullOrEmpty(dnt) && (dnt == "1");
        }

        /// <summary>
        ///     Check the current request is from the most important crawlers
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static bool IsSearchCrawler(this WebRequest request) {
            // HttpWebRequest is deprecated in .NET 6+, but we handle it safely here
            string? userAgent = (request is HttpWebRequest httpRequest) 
                ? httpRequest.UserAgent 
                : request.Headers.Get("User-Agent");

            if (string.IsNullOrEmpty(userAgent)) return false;

            // Real crawler User-Agents contain the bot name plus extra tokens (e.g. "Mozilla/5.0 (compatible; Googlebot/2.1; ...)"),
            // so a substring match is required: an exact match would never succeed.
            foreach (string crawler in s_crawlers) {
                if (userAgent!.IndexOf(crawler, StringComparison.OrdinalIgnoreCase) >= 0) {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        ///     Get root url (Host Name + Port No) from an <see cref="HttpRequestMessage"/>.
        /// </summary>
        public static string GetRootUrl(this HttpRequestMessage request) {
            Uri? uri = request.RequestUri;
            return uri is not null && uri.IsAbsoluteUri ? uri.GetRootUrl() : string.Empty;
        }

        /// <summary>
        ///     Get the canonical Url from an <see cref="HttpRequestMessage"/>.
        /// </summary>
        public static string GetCanonicalUrl(this HttpRequestMessage request) {
            Uri? uri = request.RequestUri;
            return uri is not null && uri.IsAbsoluteUri ? uri.GetCanonicalUrl() : string.Empty;
        }

        /// <summary>
        ///     Check whether the request carries the Do Not Track header ("DNT: 1").
        /// </summary>
        public static bool HasDoNotTrackHeader(this HttpRequestMessage request) {
            return TryGetHeaderValue(request, "DNT", out string? dnt) && dnt == "1";
        }

        /// <summary>
        ///     Check whether the request comes from one of the most important crawlers.
        /// </summary>
        public static bool IsSearchCrawler(this HttpRequestMessage request) {
            if (!TryGetHeaderValue(request, "User-Agent", out string? userAgent) || string.IsNullOrEmpty(userAgent)) {
                return false;
            }

            foreach (string crawler in s_crawlers) {
                if (userAgent!.IndexOf(crawler, StringComparison.OrdinalIgnoreCase) >= 0) {
                    return true;
                }
            }
            return false;
        }

        private static bool TryGetHeaderValue(HttpRequestMessage request, string headerName, out string? value) {
            if (request.Headers.TryGetValues(headerName, out IEnumerable<string>? values) && values is not null) {
                // Known headers such as User-Agent can be split into multiple values; rejoin them so the match sees the full value.
                value = string.Join(" ", values);
                return !string.IsNullOrEmpty(value);
            }
            value = null;
            return false;
        }

        private static readonly string[] s_crawlers = new[] {
            "AcoonBot",
            "AhrefsBot",
            "Baiduspider",
            "Bingbot",
            "DuckDuckBot",
            "ExaBot",
            "Exabot",
            "Googlebot",
            "Googlebot-Image",
            "Googlebot-News",
            "SeznamBot",
            "Slurp",
            "Speedy Spider",
            "Vagabondo",
            "Yahoo! Slurp",
            "YandexBot",
            "YandexImages",
            "bingbot",
            "ccbot",
            "facebookexternalhit",
            "facebot",
            "ia_archiver",
            "msnbot",
        };

    }
}
