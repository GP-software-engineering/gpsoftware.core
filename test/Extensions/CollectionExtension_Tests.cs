using GPSoftware.Core.Extensions;

namespace GPSoftware.core.Tests.Extensions {

    public class CollectionExtension_Tests {

        [Fact]
        public void GetElementAtOrDefault_ShouldReturnElement_WhenIndexInRange() {
            var items = new List<string> { "A", "B", "C" };
            items.GetElementAtOrDefault(1).ShouldBe("B");
        }

        [Fact]
        public void GetElementAtOrDefault_ShouldReturnDefault_WhenIndexOutOfRangeOrNegative() {
            var items = new List<string> { "A", "B", "C" };
            items.GetElementAtOrDefault(5).ShouldBeNull();
            items.GetElementAtOrDefault(-1).ShouldBeNull();
        }

        [Fact]
        public void GetElementAtOrDefault_ShouldWorkWithLazyEnumerable() {
            static IEnumerable<int> Lazy() { yield return 10; yield return 20; }

            Lazy().GetElementAtOrDefault(1).ShouldBe(20);
            Lazy().GetElementAtOrDefault(9).ShouldBe(0);
        }

        [Fact]
        public void GetElementAtOrDefault_ShouldReturnDefault_ForNullSource() {
            IEnumerable<string> source = null!;
            source.GetElementAtOrDefault(0).ShouldBeNull();
        }

        [Fact]
        public void IsNullOrEmpty_ShouldDetectEmptyAndNullCollections() {
            List<int> nullList = null!;
            nullList.IsNullOrEmpty().ShouldBeTrue();
            new List<int>().IsNullOrEmpty().ShouldBeTrue();
            new List<int> { 1 }.IsNullOrEmpty().ShouldBeFalse();
        }

        [Fact]
        public void AddIfNotContains_ShouldAddOnlyOnce() {
            var items = new List<string> { "A" };

            items.AddIfNotContains("A").ShouldBeFalse();
            items.AddIfNotContains("B").ShouldBeTrue();
            items.Count.ShouldBe(2);
        }
    }
}