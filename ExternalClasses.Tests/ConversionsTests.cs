using Xunit;

namespace ExternalClasses.Tests
{
    public class ConversionsTests
    {
        [Theory]
        [InlineData(0, 0, 0, "0, 0, 0, 100")]
        [InlineData(255, 255, 255, "0, 0, 0, 0")]
        [InlineData(255, 0, 0, "0, 100, 100, 0")]
        [InlineData(0, 255, 0, "100, 0, 100, 0")]
        [InlineData(0, 0, 255, "100, 100, 0, 0")]
        public void RGBToCMYK_UsesBlackInkForTheCommonComponent(int r, int g, int b, string expected)
        {
            Assert.Equal(expected, Conversions.RGBToCMYK(r, g, b));
        }

        [Theory]
        [InlineData(0, 0, 0, "0, 0%, 0%")]
        [InlineData(255, 255, 255, "0, 0%, 100%")]
        [InlineData(255, 0, 0, "0, 100%, 100%")]
        [InlineData(0, 255, 0, "120, 100%, 100%")]
        [InlineData(0, 0, 255, "240, 100%, 100%")]
        public void RGBToHSV_ReportsHueSaturationAndValue(int r, int g, int b, string expected)
        {
            Assert.Equal(expected, Conversions.RGBToHSV(r, g, b));
        }

        [Theory]
        [InlineData(0, 0, 0, "0, 0%, 0%")]
        [InlineData(255, 255, 255, "0, 0%, 100%")]
        [InlineData(51, 51, 51, "0, 0%, 20%")]
        [InlineData(255, 0, 0, "0, 100%, 50%")]
        [InlineData(0, 255, 0, "120, 100%, 50%")]
        [InlineData(0, 0, 255, "240, 100%, 50%")]
        public void RGBToHSL_ReportsLightnessEvenWhenSaturationIsZero(int r, int g, int b, string expected)
        {
            Assert.Equal(expected, Conversions.RGBToHSL(r, g, b));
        }
    }
}
