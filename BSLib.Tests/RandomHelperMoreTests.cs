using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace BSLib
{
    [TestFixture]
    public class RandomHelperMoreTests
    {
        [Test]
        public void Test_GetRandomRange()
        {
            for (int i = 0; i < 100; i++) {
                int val = RandomHelper.GetRandom(10);
                Assert.GreaterOrEqual(val, 0);
                Assert.Less(val, 10);
            }
        }

        [Test]
        public void Test_GetBoundedRnd()
        {
            for (int i = 0; i < 100; i++) {
                int val = RandomHelper.GetBoundedRnd(5, 15);
                Assert.GreaterOrEqual(val, 5);
                Assert.LessOrEqual(val, 15);
            }
        }

        [Test]
        public void Test_GetRandomPoint()
        {
            var area = ExtRect.CreateBounds(10, 20, 30, 40);
            for (int i = 0; i < 50; i++) {
                ExtPoint pt = RandomHelper.GetRandomPoint(area);
                Assert.IsTrue(area.Contains(pt));
            }
        }

        [Test]
        public void Test_GetRandomItem()
        {
            int[] array = { 1, 2, 3 };
            for (int i = 0; i < 30; i++) {
                CollectionAssert.Contains(array, RandomHelper.GetRandomItem(array));
            }

            var list = new List<string> { "a", "b" };
            CollectionAssert.Contains(list, RandomHelper.GetRandomItem(list));
        }

        [Test]
        public void Test_GetRandomItemEmptyList()
        {
            Assert.IsNull(RandomHelper.GetRandomItem(new List<string>()));
        }

        [Test]
        public void Test_GetRandomEnum()
        {
            for (int i = 0; i < 20; i++) {
                DayOfWeek day = RandomHelper.GetRandomEnum<DayOfWeek>(typeof(DayOfWeek));
                Assert.GreaterOrEqual((int)day, 0);
                Assert.Less((int)day, 7);
            }
        }

        // D14 fix: the RandSeed field drives the engine after Randomize()
        [Test]
        public void Test_RandSeed()
        {
            RandomHelper.RandSeed = 12345;
            RandomHelper.Randomize();
            int first = RandomHelper.GetRandom(1000000);

            RandomHelper.RandSeed = 12345;
            RandomHelper.Randomize();
            int second = RandomHelper.GetRandom(1000000);

            Assert.AreEqual(first, second);
        }
    }
}
