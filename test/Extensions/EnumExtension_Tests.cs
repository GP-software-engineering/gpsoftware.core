using GPSoftware.Core.Extensions;

namespace GPSoftware.core.Tests.Extensions {

    public class EnumExtension_Tests {

        private enum DummyFlags { None = 0, A = 1, B = 2, C = 4 }

        [Theory]
        [InlineData(0u, 0u)]
        [InlineData(1u, 1u)]
        [InlineData(3u, 2u)]
        [InlineData(0xFFu, 8u)]
        [InlineData(0x80000000u, 1u)]
        [InlineData(0xFFFFFFFFu, 32u)]
        public void CountFlags_ShouldCountSetBits(uint flags, uint expected) {
            flags.CountFlags<DummyFlags>().ShouldBe(expected);
        }

        [Fact]
        public void CountFlags_IntAndByteOverloads_ShouldDelegate() {
            ((int)0x0F).CountFlags<DummyFlags>().ShouldBe(4u);
            ((byte)0x07).CountFlags<DummyFlags>().ShouldBe(3u);
        }

        [Fact]
        public void ConvertToType_ShouldReturnValue_WhenDefined() {
            DummyFlags? fromInt = 1.ConvertToType<DummyFlags>();
            fromInt.ShouldBe((DummyFlags?)DummyFlags.A);

            DummyFlags? fromNullableInt = ((int?)2).ConvertToType<DummyFlags>();
            fromNullableInt.ShouldBe((DummyFlags?)DummyFlags.B);
        }

        [Fact]
        public void ConvertToType_ShouldReturnDefault_WhenUndefined() {
            DummyFlags? undefined = 99.ConvertToType<DummyFlags>();
            undefined.ShouldBeNull();

            DummyFlags? withFallback = 99.ConvertToType<DummyFlags>(DummyFlags.C);
            withFallback.ShouldBe((DummyFlags?)DummyFlags.C);
        }

        [Fact]
        public void ConvertToType_FromString_ShouldBeCaseInsensitive() {
            "a".ConvertToType(DummyFlags.None).ShouldBe(DummyFlags.A);
            "unknown".ConvertToType(DummyFlags.C).ShouldBe(DummyFlags.C);
            "".ConvertToType(DummyFlags.B).ShouldBe(DummyFlags.B);
        }

        [Fact]
        public void TryParseEnum_ShouldParseCaseInsensitive() {
            "a".TryParseEnum<DummyFlags>(out DummyFlags result).ShouldBeTrue();
            result.ShouldBe(DummyFlags.A);
        }

        [Fact]
        public void TryParseEnum_ShouldReturnFalse_ForInvalidOrUndefined() {
            "not-a-flag".TryParseEnum<DummyFlags>(out _).ShouldBeFalse();
            "99".TryParseEnum<DummyFlags>(out _).ShouldBeFalse();
            ((string?)null).TryParseEnum<DummyFlags>(out _).ShouldBeFalse();
        }
    }
}