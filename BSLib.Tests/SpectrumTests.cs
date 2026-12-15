using NUnit.Framework;

namespace BSLib.DataViz.Model
{
    [TestFixture]
    public class SpectrumTests
    {
        [Test]
        public void Test_Bounds()
        {
            Assert.AreEqual(380.0, Spectrum.WavelengthMinimum);
            Assert.AreEqual(780.0, Spectrum.WavelengthMaximum);
        }

        [Test]
        public void Test_OutOfRangeIsBlack()
        {
            Assert.AreEqual(0xFF000000u, (uint)Spectrum.WavelengthToRGB(200));
            Assert.AreEqual(0xFF000000u, (uint)Spectrum.WavelengthToRGB(1000));
        }

        [Test]
        public void Test_BlueRegion()
        {
            int color = Spectrum.WavelengthToRGB(400);
            byte a, r, g, b;
            GfxHelper.DecomposeARGB(color, out a, out r, out g, out b);
            Assert.AreEqual(255, a);
            Assert.Greater(b, r);
            Assert.Greater(b, g);
        }

        [Test]
        public void Test_GreenRegion()
        {
            int color = Spectrum.WavelengthToRGB(530);
            byte a, r, g, b;
            GfxHelper.DecomposeARGB(color, out a, out r, out g, out b);
            Assert.Greater(g, r);
            Assert.Greater(g, b);
        }

        [Test]
        public void Test_RedRegion()
        {
            int color = Spectrum.WavelengthToRGB(700);
            byte a, r, g, b;
            GfxHelper.DecomposeARGB(color, out a, out r, out g, out b);
            Assert.Greater(r, g);
            Assert.Greater(r, b);
        }
    }
}
