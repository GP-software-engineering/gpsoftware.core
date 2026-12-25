using GPSoftware.Core.Validation;

namespace GPSoftware.Core.Tests.Validation {

    public class MemberNameComparer_Tests {

        [Fact]
        public void Equals_ShouldMatchSimpleAndPrefixedNamesSymmetrically() {
            var comparer = MemberNameComparer.Default;

            comparer.Equals("Name", "Name").ShouldBeTrue();
            comparer.Equals("Customer.Name", "Name").ShouldBeTrue();
            comparer.Equals("Name", "Customer.Name").ShouldBeTrue();
            comparer.Equals("Name", "Other").ShouldBeFalse();
        }

        [Fact]
        public void Equals_ShouldHandleNullsAccordingToStandardContract() {
            var comparer = MemberNameComparer.Default;

            comparer.Equals(null, null).ShouldBeTrue();
            comparer.Equals("Name", null).ShouldBeFalse();
            comparer.Equals(null, "Name").ShouldBeFalse();
        }

        [Fact]
        public void EqualNames_ShouldHaveSameHashCode() {
            var comparer = MemberNameComparer.Default;

            comparer.Equals("Customer.Name", "Name").ShouldBeTrue();
            comparer.GetHashCode("Customer.Name").ShouldBe(comparer.GetHashCode("Name"));
        }

        [Fact]
        public void HashSet_ShouldTreatPrefixedAndSimpleNameAsSame() {
            var set = new HashSet<string>(MemberNameComparer.Default) { "Customer.Name" };

            set.Contains("Name").ShouldBeTrue();
        }
    }
}