using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace BSLib
{
    [TestFixture]
    public class SortHelperMoreTests
    {
        private static readonly Comparison<int> IntCompare = (a, b) => a.CompareTo(b);

        private static List<int> CreateRandomList(int count, int seed)
        {
            var random = new Random(seed);
            var data = new List<int>(count);
            for (int i = 0; i < count; i++) data.Add(random.Next(-1000, 1000));
            return data;
        }

        [Test]
        public void Test_QuickSort_Parity()
        {
            List<int> data = CreateRandomList(2000, 11);
            int[] expected = data.ToArray();
            Array.Sort(expected);

            SortHelper.QuickSort(data, IntCompare);
            CollectionAssert.AreEqual(expected, data);
        }

        [Test]
        public void Test_MergeSort_Parity()
        {
            List<int> data = CreateRandomList(2000, 12);
            int[] expected = data.ToArray();
            Array.Sort(expected);

            SortHelper.MergeSort(data, IntCompare);
            CollectionAssert.AreEqual(expected, data);
        }

        // D38 fix: the left element wins ties, the merge is stable
        [Test]
        public void Test_MergeSort_Stability()
        {
            // equal keys keep the original order
            var data = new List<KeyValuePair<int, int>>();
            for (int i = 0; i < 100; i++) data.Add(new KeyValuePair<int, int>(i % 3, i));

            SortHelper.MergeSort(data, (a, b) => a.Key.CompareTo(b.Key));

            for (int i = 1; i < data.Count; i++) {
                Assert.GreaterOrEqual(data[i].Key, data[i - 1].Key);
                if (data[i].Key == data[i - 1].Key) {
                    Assert.Greater(data[i].Value, data[i - 1].Value);
                }
            }
        }

        [Test]
        public void Test_QuickSort_Boundary()
        {
            var empty = new List<int>();
            SortHelper.QuickSort(empty, IntCompare);
            Assert.AreEqual(0, empty.Count);

            var single = new List<int> { 42 };
            SortHelper.QuickSort(single, IntCompare);
            Assert.AreEqual(42, single[0]);

            Assert.Throws(typeof(ArgumentNullException), () => { SortHelper.QuickSort<int>(null, IntCompare); });
        }
    }
}
