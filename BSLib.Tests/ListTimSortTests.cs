using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace BSLib
{
    [TestFixture]
    public class ListTimSortTests
    {
        private static readonly Comparison<int> IntCompare = (a, b) => a.CompareTo(b);

        private static int[] CreateRandomArray(int count, int seed)
        {
            var random = new Random(seed);
            var data = new int[count];
            for (int i = 0; i < count; i++) data[i] = random.Next(-1000, 1000);
            return data;
        }

        [Test]
        public void Test_ParityWithBcl_Small()
        {
            int[] data = CreateRandomArray(30, 1);
            int[] expected = (int[])data.Clone();
            Array.Sort(expected);

            List<int> list = new List<int>(data);
            ListTimSort<int>.Sort(list, IntCompare);
            CollectionAssert.AreEqual(expected, list);
        }

        [Test]
        public void Test_ParityWithBcl_Large()
        {
            int[] data = CreateRandomArray(5000, 2);
            int[] expected = (int[])data.Clone();
            Array.Sort(expected);

            List<int> list = new List<int>(data);
            ListTimSort<int>.Sort(list, IntCompare);
            CollectionAssert.AreEqual(expected, list);
        }

        [Test]
        public void Test_ParityWithBcl_Range()
        {
            int[] data = CreateRandomArray(500, 3);
            int[] expected = (int[])data.Clone();
            Array.Sort(expected, 10, 390, null); // range [10..400) = 390 elements

            List<int> list = new List<int>(data);
            ListTimSort<int>.Sort(list, 10, 400, IntCompare);
            for (int i = 0; i < 10; i++) Assert.AreEqual(data[i], list[i]);
            for (int i = 400; i < 500; i++) Assert.AreEqual(data[i], list[i]);
            CollectionAssert.AreEqual(expected, list);
        }

        [Test]
        public void Test_AlreadySorted()
        {
            var list = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            ListTimSort<int>.Sort(list, IntCompare);
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }, list);
        }

        [Test]
        public void Test_Descending()
        {
            var list = new List<int> { 9, 8, 7, 6, 5, 4, 3, 2, 1 };
            ListTimSort<int>.Sort(list, IntCompare);
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 }, list);
        }

        [Test]
        public void Test_Duplicates()
        {
            var list = new List<int> { 5, 1, 5, 1, 5, 1, 5, 1 };
            ListTimSort<int>.Sort(list, IntCompare);
            CollectionAssert.AreEqual(new[] { 1, 1, 1, 1, 5, 5, 5, 5 }, list);
        }

        [Test]
        public void Test_Stability()
        {
            // items sorted by key only; the original order of equal keys must survive
            var list = new List<KeyValuePair<int, int>>();
            for (int i = 0; i < 100; i++) list.Add(new KeyValuePair<int, int>(i % 5, i));

            ListTimSort<KeyValuePair<int, int>>.Sort(list, (a, b) => a.Key.CompareTo(b.Key));

            for (int i = 1; i < list.Count; i++) {
                Assert.GreaterOrEqual(list[i].Key, list[i - 1].Key);
                if (list[i].Key == list[i - 1].Key) {
                    Assert.Greater(list[i].Value, list[i - 1].Value);
                }
            }
        }

        [Test]
        public void Test_Boundary()
        {
            var list = new List<int>();
            ListTimSort<int>.Sort(list, IntCompare); // empty, no-op

            list.Add(1);
            ListTimSort<int>.Sort(list, IntCompare); // single element

            Assert.Throws(typeof(ArgumentNullException), () => { ListTimSort<int>.Sort(null, IntCompare); });
            Assert.Throws(typeof(ArgumentException), () => { ListTimSort<int>.Sort(new List<int>(), 5, 2, IntCompare); });
        }
    }
}
