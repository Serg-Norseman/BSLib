using System;
using NUnit.Framework;

namespace BSLib
{
    [TestFixture]
    public class GfxHelperMoreTests
    {
        [Test]
        public void Test_MakeDecomposeArgb()
        {
            int color = GfxHelper.MakeArgb(0x12, 0x34, 0x56, 0x78);
            byte a, r, g, b;
            GfxHelper.DecomposeARGB(color, out a, out r, out g, out b);
            Assert.AreEqual(0x12, a);
            Assert.AreEqual(0x34, r);
            Assert.AreEqual(0x56, g);
            Assert.AreEqual(0x78, b);
        }

        [Test]
        public void Test_Blend()
        {
            int black = GfxHelper.MakeArgb(255, 0, 0, 0);
            int white = GfxHelper.MakeArgb(255, 255, 255, 255);
            int red = GfxHelper.MakeArgb(255, 255, 0, 0);
            int blue = GfxHelper.MakeArgb(255, 0, 0, 255);

            Assert.AreEqual(red, GfxHelper.Blend(red, blue, 1.0f));
            Assert.AreEqual(blue, GfxHelper.Blend(red, blue, 0.0f));

            int mix = GfxHelper.Blend(black, white, 0.5f);
            byte a, r, g, b;
            GfxHelper.DecomposeARGB(mix, out a, out r, out g, out b);
            Assert.AreEqual(255, a);
            Assert.AreEqual(127, r);
            Assert.AreEqual(127, g);
            Assert.AreEqual(127, b);
        }

        [Test]
        public void Test_DarkerLighter()
        {
            Assert.AreEqual(GfxHelper.MakeArgb(255, 0, 0, 0), GfxHelper.Darker(GfxHelper.MakeArgb(255, 255, 0, 0), 1.0f));
            Assert.AreEqual(GfxHelper.MakeArgb(255, 255, 0, 0), GfxHelper.Darker(GfxHelper.MakeArgb(255, 255, 0, 0), 0.0f));
            Assert.AreEqual(0xFFFFFF, GfxHelper.Lighter(0x808080, 1.0f) & 0xFFFFFF);
        }

        [Test]
        public void Test_ZoomToFit()
        {
            Assert.AreEqual(2.0f, GfxHelper.ZoomToFit(50, 20, 100, 50), 0.0001f);
            Assert.AreEqual(1.0f, GfxHelper.ZoomToFit(100, 50, 100, 50), 0.0001f);
            Assert.AreEqual(0.5f, GfxHelper.ZoomToFit(200, 100, 100, 50), 0.0001f);
        }

        // D23 fix: an empty target viewport scales to zero explicitly
        [Test]
        public void Test_ZoomToFit_ZeroTarget()
        {
            Assert.AreEqual(0.0f, GfxHelper.ZoomToFit(100, 50, 0, 0), 0.0001f);
        }

        [Test]
        public void Test_MidPt()
        {
            ExtPoint mid = GfxHelper.MidPt(new ExtPoint(0, 0), new ExtPoint(10, 10));
            Assert.AreEqual(5, mid.X);
            Assert.AreEqual(5, mid.Y);
        }

        [Test]
        public void Test_GetCirclePoints()
        {
            ExtPoint[] pts = GfxHelper.GetCirclePoints(new ExtPoint(0, 0), 4, 10);
            Assert.AreEqual(4, pts.Length);
            foreach (var pt in pts) {
                Assert.AreEqual(10, MathHelper.Distance(0, 0, pt.X, pt.Y));
            }
        }

        // D22 fix: the Try* variants distinguish an origin intersection
        // from the "no intersection" case
        [Test]
        public void Test_IntersectLine2Line_AtOrigin()
        {
            ExtPointF pt;
            bool ok = GfxHelper.TryIntersectLine2Line(
                new ExtPointF(-1, -1), new ExtPointF(1, 1),
                new ExtPointF(-1, 1), new ExtPointF(1, -1), out pt);
            Assert.IsTrue(ok);
            Assert.AreEqual(0.0f, pt.X, 0.0001f);
            Assert.AreEqual(0.0f, pt.Y, 0.0001f);
        }

        [Test]
        public void Test_IntersectLine2Line_Parallel()
        {
            ExtPointF pt = GfxHelper.IntersectLine2Line(
                new ExtPointF(0, 0), new ExtPointF(1, 0),
                new ExtPointF(0, 1), new ExtPointF(1, 1));
            Assert.IsTrue(pt.IsEmpty);
        }
    }
}
