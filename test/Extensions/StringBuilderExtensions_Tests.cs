using System.Text;
using GPSoftware.Core.Extensions;

namespace GPSoftware.core.Tests.Extensions {

    public class StringBuilderExtensions_Tests {

        [Fact]
        public void AppendFormatLine_ShouldFormatAndAppendNewLine() {
            var sb = new StringBuilder();
            var result = sb.AppendFormatLine("{0}-{1}", "a", 1);

            result.ShouldBeSameAs(sb);
            sb.ToString().ShouldBe($"a-1{Environment.NewLine}");
        }

        [Fact]
        public void AppendIf_ShouldAppendOnlyWhenConditionIsTrue() {
            var sb = new StringBuilder();
            sb.Append("x").AppendIf(true, "y").AppendIf(false, "z");

            sb.ToString().ShouldBe("xy");
        }

        [Fact]
        public void AppendIf_WithFactory_ShouldBeLazy() {
            var sb = new StringBuilder();
            bool invoked = false;

            sb.AppendIf(false, () => { invoked = true; return "never"; });
            invoked.ShouldBeFalse();
            sb.ToString().ShouldBe(string.Empty);

            sb.AppendIf(true, () => { invoked = true; return "yes"; });
            invoked.ShouldBeTrue();
            sb.ToString().ShouldBe("yes");
        }

        [Fact]
        public void AppendLine_WithEnumerable_ShouldAppendEachLine() {
            var sb = new StringBuilder();
            sb.AppendLine(new[] { "one", "two" });

            sb.ToString().ShouldBe($"one{Environment.NewLine}two{Environment.NewLine}");
        }

        [Fact]
        public void AppendLine_WithNullEnumerable_ShouldLeaveBuilderUnchanged() {
            var sb = new StringBuilder("start");
            sb.AppendLine((IEnumerable<string>)null!);

            sb.ToString().ShouldBe("start");
        }

        [Fact]
        public void Methods_ShouldThrow_WhenBuilderIsNull() {
            StringBuilder sb = null!;
            Should.Throw<ArgumentNullException>(() => sb.AppendFormatLine("{0}", 1));
            Should.Throw<ArgumentNullException>(() => sb.AppendIf(true, "x"));
            Should.Throw<ArgumentNullException>(() => sb.AppendIf(true, () => "x"));
            Should.Throw<ArgumentNullException>(() => sb.AppendLine(new[] { "x" }));
        }
    }
}