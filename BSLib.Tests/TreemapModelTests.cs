using NUnit.Framework;

namespace BSLib.DataViz.TreeMap
{
    [TestFixture]
    public class TreemapModelTests
    {
        [Test]
        public void Test_ItemsAndHierarchy()
        {
            var model = new TreemapModel();
            MapItem a = model.CreateItem(null, "a", 10);
            MapItem b = model.CreateItem(null, "b", 20);
            MapItem b1 = model.CreateItem(b, "b1", 5);
            MapItem b2 = model.CreateItem(b, "b2", 15);

            Assert.AreEqual(2, model.Items.Count);
            Assert.AreEqual(2, b.Items.Count);
            Assert.AreSame(b, b1.Parent);
            Assert.IsNull(a.Parent);

            Assert.AreEqual(10, a.Size);
            a.CalculateSize();
            b.CalculateSize();
            Assert.AreEqual(10, a.GetCalcSize());
            Assert.AreEqual(20, b.GetCalcSize());
        }

        [Test]
        public void Test_CalcLayout_FillsBounds()
        {
            var model = new TreemapModel();
            model.CreateItem(null, "a", 10);
            model.CreateItem(null, "b", 30);
            model.CreateItem(null, "c", 60);

            var bounds = new MapRect(0, 0, 100, 100);
            model.CalcLayout(model.Items, bounds, 0, 0);

            double totalArea = 0;
            foreach (MapItem item in model.Items) {
                totalArea += item.Bounds.W * item.Bounds.H;
                Assert.GreaterOrEqual(item.Bounds.X, 0);
                Assert.GreaterOrEqual(item.Bounds.Y, 0);
                Assert.LessOrEqual(item.Bounds.X + item.Bounds.W, 100.5);
                Assert.LessOrEqual(item.Bounds.Y + item.Bounds.H, 100.5);
            }
            Assert.AreEqual(10000.0, totalArea, 1.0);
        }

        [Test]
        public void Test_FindByCoord()
        {
            var model = new TreemapModel();
            model.CreateItem(null, "a", 50);
            model.CreateItem(null, "b", 50);

            var bounds = new MapRect(0, 0, 100, 100);
            model.CalcLayout(model.Items, bounds, 0, 0);

            MapItem found = model.FindByCoord(5, 5);
            Assert.IsNotNull(found);
            Assert.AreEqual("a", found.Name);

            MapItem upper;
            found = model.FindByCoord(model.Items, 95, 95, out upper);
            Assert.IsNotNull(found);
            Assert.AreEqual("b", found.Name);
            Assert.IsNotNull(upper);
        }

        [Test]
        public void Test_MapRectBasics()
        {
            var rect = new MapRect(0, 0, 10, 5);
            Assert.AreEqual(2.0f, rect.GetAspectRatio(), 0.0001);

            Assert.IsTrue(rect.Contains(0, 0));
            Assert.IsTrue(rect.Contains(9, 4));
            Assert.IsFalse(rect.Contains(10, 5)); // exclusive bottom-right

            rect.SetRect(1, 1, 8, 8);
            Assert.AreEqual(1, rect.X);

            // Inflate(headerHeight, padding): header on top, padding on all sides
            rect.Inflate(2, 3);
            Assert.AreEqual(4, rect.X);
            Assert.AreEqual(3, rect.Y);
            Assert.AreEqual(2, rect.W);
            Assert.AreEqual(3, rect.H);
        }
    }
}
