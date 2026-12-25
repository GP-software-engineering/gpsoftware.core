using GPSoftware.Core.Time;

namespace GPSoftware.Core.Tests.Time {

    public class Clock_Tests {

        [Fact]
        public void SystemClock_ShouldExposeCurrentTime() {
            DateTime before = DateTime.UtcNow.AddSeconds(-1);
            DateTime utcNow = SystemClock.Instance.UtcNow;
            DateTime after = DateTime.UtcNow.AddSeconds(1);

            utcNow.ShouldBeGreaterThanOrEqualTo(before);
            utcNow.ShouldBeLessThanOrEqualTo(after);
            SystemClock.Instance.Now.Kind.ShouldBe(DateTimeKind.Local);
            SystemClock.Instance.UtcNowOffset.Offset.ShouldBe(TimeSpan.Zero);
        }

#if NET6_0_OR_GREATER
        [Fact]
        public void SystemClock_Today_ShouldMatchDateOnlyToday() {
            SystemClock.Instance.Today.ShouldBe(DateOnly.FromDateTime(DateTime.Today));
        }
#endif
    }
}