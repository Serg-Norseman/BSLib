using System;
using NUnit.Framework;

namespace BSLib
{
    [TestFixture]
    public class ArrayHelperMoreTests
    {
        [Test]
        public void Test_SubArray_Bytes()
        {
            byte[] data = { 1, 2, 3, 4, 5, 6 };

            byte[] sub = ArrayHelper.SubArray(data, 1, 3);
            Assert.AreEqual(3, sub.Length);
            Assert.AreEqual(2, sub[0]);
            Assert.AreEqual(4, sub[2]);

            byte[] tail = ArrayHelper.SubArray(data, 4);
            Assert.AreEqual(2, tail.Length);
            Assert.AreEqual(5, tail[0]);
        }

        [Test]
        public void Test_ConcatArrays_NonByte()
        {
            int[] a1 = { 1, 2, 3 };
            int[] a2 = { 4, 5 };
            int[] result = ArrayHelper.ConcatArrays(a1, a2);
            Assert.AreEqual(5, result.Length);
            Assert.AreEqual(1, result[0]);
            Assert.AreEqual(5, result[4]);
        }

        [Test]
        public void Test_ConcatArrays_Bytes()
        {
            byte[] a1 = { 1, 2, 3 };
            byte[] a2 = { 4, 5 };
            byte[] result = ArrayHelper.ConcatArrays(a1, a2);
            Assert.AreEqual(5, result.Length);
            Assert.AreEqual(4, result[3]);
        }

        [Test]
        public void Test_IndexNoNull()
        {
            string[] array = { "a", "b", "c" };
            Assert.AreEqual(1, ArrayHelper.IndexOf(array, "b"));
            Assert.AreEqual(-1, ArrayHelper.IndexOf(array, "z"));
        }

        [Test]
        public void Test_IndexWithNull()
        {
            string[] array = { "a", null, "c" };
            Assert.AreEqual(1, ArrayHelper.IndexOf(array, null));
        }

        [Test]
        public void Test_BinarySearch()
        {
            int[] sorted = { 2, 4, 6, 8, 10 };

            Assert.AreEqual(2, ArrayHelper.BinarySearch(sorted, 6, (a, b) => a.CompareTo(b)));
            Assert.AreEqual(~3, ArrayHelper.BinarySearch(sorted, 7, (a, b) => a.CompareTo(b)));
            Assert.AreEqual(~0, ArrayHelper.BinarySearch(sorted, 1, (a, b) => a.CompareTo(b)));
            Assert.AreEqual(~5, ArrayHelper.BinarySearch(sorted, 11, (a, b) => a.CompareTo(b)));
        }

        [Test]
        public void Test_ArgumentChecks()
        {
            Assert.Throws(typeof(ArgumentNullException), () => { ArrayHelper.ConcatArrays<int>(null, new int[0]); });
            Assert.Throws(typeof(ArgumentNullException), () => { ArrayHelper.SubArray<int>(null, 0, 1); });
            Assert.Throws(typeof(ArgumentOutOfRangeException), () => { ArrayHelper.SubArray(new byte[2], -1, 1); });
        }
    }
}
