using GPSoftware.Core.Extensions;

namespace GPSoftware.core.Tests.Extensions {

    public class EnumerableExtensions_Tests {

        [Fact]
        public void ForEach_ShouldInvokeActionForEachElement() {
            int sum = 0;

            new[] { 1, 2, 3 }.ForEach(x => sum += x);

            sum.ShouldBe(6);
        }

        [Fact]
        public void ForEach_ShouldThrow_WhenArgumentsAreNull() {
            IEnumerable<int> items = null!;
            Should.Throw<ArgumentNullException>(() => items.ForEach(_ => { }));
            Should.Throw<ArgumentNullException>(() => new[] { 1 }.ForEach(null!));
        }

        [Fact]
        public void Batch_ShouldSplitSequenceIntoBatches() {
            var batches = new[] { 1, 2, 3, 4, 5 }.Batch(2).ToList();

            batches.Count.ShouldBe(3);
            batches[0].ToArray().ShouldBe(new[] { 1, 2 });
            batches[1].ToArray().ShouldBe(new[] { 3, 4 });
            batches[2].ToArray().ShouldBe(new[] { 5 });
        }

        [Fact]
        public void Batch_ShouldReturnNoBatches_ForEmptySequence() {
            Array.Empty<int>().Batch(3).ToList().ShouldBeEmpty();
        }

        [Fact]
        public void Batch_ShouldThrow_ForInvalidSize() {
            Should.Throw<ArgumentOutOfRangeException>(() => new[] { 1 }.Batch(0));
        }
    }
}