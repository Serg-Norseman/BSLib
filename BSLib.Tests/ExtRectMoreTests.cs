using NUnit.Framework;

namespace BSLib
{
    [TestFixture]
    public class ExtRectMoreTests
    {
        [Test]
        public void Test_CreateAndSize()
        {
            ExtRect rt = ExtRect.Create(2, 3, 11, 12);
            Assert.AreEqual(2, rt.Left);
            Assert.AreEqual(3, rt.Top);
            Assert.AreEqual(11, rt.Right);
            Assert.AreEqual(12, rt.Bottom);
            Assert.AreEqual(10, rt.Width);
            Assert.AreEqual(10, rt.Height);
            Assert.AreEqual(100, rt.Square);

            // inclusive bounds: right/bottom belong to the rectangle
            Assert.IsTrue(rt.Contains(11, 12));
            Assert.IsFalse(rt.Contains(12, 12));

            ExtRect bounds = ExtRect.CreateBounds(2, 3, 10, 10);
            Assert.AreEqual(11, bounds.Right);
            Assert.AreEqual(12, bounds.Bottom);
        }

        [Test]
        public void Test_Empty()
        {
            ExtRect rt = ExtRect.CreateEmpty();
            Assert.IsTrue(rt.IsEmpty());
            Assert.AreEqual(0, rt.Width);
            Assert.IsTrue(ExtRect.Empty.IsEmpty());
        }

        [Test]
        public void Test_OffsetInflate()
        {
            ExtRect rt = ExtRect.Create(10, 10, 19, 19);
            rt.Offset(5, 5);
            Assert.AreEqual(15, rt.Left);
            Assert.AreEqual(24, rt.Right);

            rt.Inflate(2, 2);
            Assert.AreEqual(13, rt.Left);
            Assert.AreEqual(13, rt.Top);
            Assert.AreEqual(26, rt.Right);
            Assert.AreEqual(26, rt.Bottom);
        }

        [Test]
        public void Test_Intersection()
        {
            ExtRect a = ExtRect.Create(0, 0, 9, 9);
            ExtRect b = ExtRect.Create(5, 5, 14, 14);
            Assert.IsTrue(a.IntersectsWith(b));
            Assert.IsTrue(a.IsIntersect(b));

            ExtRect c = ExtRect.Create(10, 10, 19, 19);
            Assert.IsFalse(a.IntersectsWith(c));
            Assert.IsFalse(a.IsIntersect(c));
        }

        [Test]
        public void Test_ContainsAndInside()
        {
            ExtRect outer = ExtRect.Create(0, 0, 99, 99);
            ExtRect inner = ExtRect.Create(10, 10, 20, 20);
            ExtRect sticking = ExtRect.Create(0, 50, 110, 60);

            Assert.IsTrue(outer.Contains(inner));
            Assert.IsFalse(outer.Contains(sticking));
            Assert.IsTrue(outer.IsInside(inner));
            Assert.IsFalse(outer.IsInside(sticking));
        }

        [Test]
        public void Test_GetCenter()
        {
            ExtRect rt = ExtRect.CreateBounds(10, 20, 11, 11);
            ExtPoint center = rt.GetCenter();
            Assert.AreEqual(15, center.X);
            Assert.AreEqual(25, center.Y);
        }

        [Test]
        public void Test_CloneEqualsToString()
        {
            ExtRect rt = ExtRect.Create(1, 2, 3, 4);
            ExtRect clone = rt.Clone();
            Assert.IsTrue(rt.Equals(clone));
            Assert.AreEqual("{X=1,Y=2,Width=3,Height=3}", rt.ToString());
        }

        // D29 fix: IsBorder requires the point to lie inside the rectangle
        [Test]
        public void Test_IsBorder()
        {
            ExtRect rt = ExtRect.Create(0, 0, 9, 9);
            Assert.IsFalse(rt.IsBorder(rt.Left, rt.Top - 1000));
        }

        // Touching rectangles (inclusive bounds) share the point x=9, but do not
        // "intersect": this matches the classic Windows RECT semantics, kept as is.
        [Test]
        public void Test_TouchingRects()
        {
            ExtRect a = ExtRect.Create(0, 0, 9, 9);
            ExtRect b = ExtRect.Create(9, 0, 19, 9);
            Assert.IsTrue(a.Contains(9, 5));
            Assert.IsTrue(b.Contains(9, 5));
            Assert.IsFalse(a.IntersectsWith(b));
        }
    }
}
