using System;
using NUnit.Framework;

namespace BSLib
{
    [TestFixture]
    public class MathHelperMoreTests
    {
        [Test]
        public void Test_Trunc()
        {
            Assert.AreEqual(5L, MathHelper.Trunc(5.9));
            Assert.AreEqual(-5L, MathHelper.Trunc(-5.9));
            Assert.AreEqual(0L, MathHelper.Trunc(0.0));
        }

        [Test]
        public void Test_Middle()
        {
            Assert.AreEqual(2, MathHelper.Middle(1, 2, 3));
            Assert.AreEqual(2, MathHelper.Middle(3, 2, 1));
            Assert.AreEqual(2, MathHelper.Middle(2, 1, 3));
            Assert.AreEqual(2, MathHelper.Middle(2, 3, 1));
            Assert.AreEqual(2, MathHelper.Middle(1, 3, 2));
            Assert.AreEqual(2, MathHelper.Middle(3, 1, 2));
            Assert.AreEqual(5, MathHelper.Middle(5, 5, 5));
        }

        [Test]
        public void Test_HasRangeIntersection()
        {
            Assert.IsTrue(MathHelper.HasRangeIntersection(0, 10, 5, 15));
            Assert.IsTrue(MathHelper.HasRangeIntersection(0, 10, 10, 20));
            Assert.IsFalse(MathHelper.HasRangeIntersection(0, 10, 11, 20));
            Assert.IsTrue(MathHelper.HasRangeIntersection(5, 15, 0, 10));
        }

        [Test]
        public void Test_Distance()
        {
            Assert.AreEqual(5, MathHelper.Distance(0, 0, 3, 4));
            Assert.AreEqual(0, MathHelper.Distance(7, 7, 7, 7));
            Assert.AreEqual(13, MathHelper.Distance(new ExtPoint(0, 5), new ExtPoint(12, 0)));
        }

        [Test]
        public void Test_Distance_Large()
        {
            int expected = (int)Math.Round(Math.Sqrt(2.0 * 50000 * 50000));
            Assert.AreEqual(expected, MathHelper.Distance(0, 0, 50000, 50000));
        }

        [Test]
        public void Test_RadiansRoundtrip()
        {
            Assert.AreEqual(180.0, MathHelper.RadiansToDegrees(Math.PI), 0.0000001);
            Assert.AreEqual(Math.PI, MathHelper.DegreesToRadians(180.0), 0.0000001);
        }
    }
}
