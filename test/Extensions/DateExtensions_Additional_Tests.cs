using GPSoftware.Core.Extensions;

namespace GPSoftware.core.Tests.Extensions {

    public class DateExtensions_Additional_Tests {

        [Fact]
        public void Min_ShouldReturnEarlierDate() {
            var a = new DateTime(2024, 1, 1);
            var b = new DateTime(2024, 1, 5);

            a.Min(b).ShouldBe(a);
            b.Min(a).ShouldBe(a);
        }

        [Fact]
        public void StartOfDay_And_EndOfDay_ShouldSetBoundaries() {
            var dt = new DateTime(2024, 3, 15, 13, 45, 30, DateTimeKind.Utc);

            dt.StartOfDay().ShouldBe(new DateTime(2024, 3, 15, 0, 0, 0, DateTimeKind.Utc));
            dt.EndOfDay().TimeOfDay.ShouldBe(TimeSpan.FromDays(1).Subtract(TimeSpan.FromTicks(1)));
            dt.EndOfDay().Kind.ShouldBe(DateTimeKind.Utc);
        }

        [Fact]
        public void IsSameDay_ShouldCompareOnlyTheDate() {
            new DateTime(2024, 3, 15, 8, 0, 0).IsSameDay(new DateTime(2024, 3, 15, 23, 0, 0)).ShouldBeTrue();
            new DateTime(2024, 3, 15).IsSameDay(new DateTime(2024, 3, 16)).ShouldBeFalse();
        }

        [Fact]
        public void Age_ShouldComputeCompletedYears() {
            var birth = new DateTime(2000, 6, 15);

            birth.Age(new DateTime(2025, 6, 14)).ShouldBe(24);
            birth.Age(new DateTime(2025, 6, 15)).ShouldBe(25);
        }

#if NET6_0_OR_GREATER
        [Fact]
        public void DateOnly_Min_IsSameDay_And_Age_ShouldWork() {
            var a = new DateOnly(2024, 1, 1);
            var b = new DateOnly(2024, 1, 5);

            DateExtensions.Min(a, b).ShouldBe(a);
            a.IsSameDay(new DateOnly(2024, 1, 1)).ShouldBeTrue();
            new DateOnly(2000, 6, 15).Age(new DateOnly(2025, 6, 14)).ShouldBe(24);
        }
#endif

        [Fact]
        public void DateTimeOffset_StartOfDay_EndOfDay_And_Age_ShouldWork() {
            var dto = new DateTimeOffset(2024, 3, 15, 13, 45, 0, TimeSpan.FromHours(2));

            dto.StartOfDay().ShouldBe(new DateTimeOffset(2024, 3, 15, 0, 0, 0, TimeSpan.FromHours(2)));
            dto.EndOfDay().TimeOfDay.ShouldBe(TimeSpan.FromDays(1).Subtract(TimeSpan.FromTicks(1)));
            new DateTimeOffset(2000, 6, 15, 0, 0, 0, TimeSpan.Zero)
                .Age(new DateTimeOffset(2025, 6, 14, 0, 0, 0, TimeSpan.Zero)).ShouldBe(24);
        }
    }
}