using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using NUnit.Framework;

namespace BSLib
{
    [TestFixture]
    public class TypeExtensionsMoreTests
    {
        [Test]
        public void Test_Clamp()
        {
            Assert.AreEqual(5, 3.Clamp(5, 10));
            Assert.AreEqual(10, 15.Clamp(5, 10));
            Assert.AreEqual(7, 7.Clamp(5, 10));
            Assert.AreEqual(5.0, 3.0.Clamp(5.0, 10.0), 0.0001);
        }

        // Java Collections.rotate semantics: positive distance rotates to the right.
        [Test]
        public void Test_Rotate()
        {
            var list = new List<int> { 1, 2, 3, 4, 5 };
            list.Rotate(2);
            CollectionAssert.AreEqual(new[] { 4, 5, 1, 2, 3 }, list);

            list.Rotate(-2);
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, list);

            list.Rotate(5);
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, list);

            list.Rotate(0);
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, list);
        }

        [Test]
        public void Test_Yield()
        {
            CollectionAssert.AreEqual(new[] { 42 }, 42.Yield());
        }

        [Test]
        public void Test_Join()
        {
            var parts = new[] { "a", "b", "c" };
            Assert.AreEqual("a,b,c", parts.Join(","));
            Assert.AreEqual("abc", ((IEnumerable<string>)parts).Join());
            Assert.AreEqual("a\r\nb\r\nc", ((IEnumerable<string>)parts).JoinLines());
        }

        [Test]
        public void Test_DictionaryExtensions()
        {
            var dict = new Dictionary<string, int>();
            dict.AddOrSet("a", 1);
            Assert.AreEqual(1, dict["a"]);
            dict.AddOrSet("a", 2);
            Assert.AreEqual(2, dict["a"]);
            Assert.AreEqual(0, dict.GetValueOrDefault("zzz"));
            Assert.AreEqual(9, new Dictionary<string, int> { { "k", 9 } }.GetValueOrDefault("k"));
        }

        [Test]
        public void Test_IsEmpty()
        {
            Assert.IsTrue(((int[])null).IsEmpty());
            Assert.IsTrue(new int[0].IsEmpty());
            Assert.IsFalse(new[] { 1 }.IsEmpty());
            Assert.IsTrue(((IList<int>)null).IsEmpty());
            Assert.IsTrue(((string)null).IsNull());
        }

        [Test]
        public void Test_ArrayIndexOf()
        {
            string[] array = { "a", null, "c" };
            Assert.AreEqual(1, array.IndexOf(null));
            Assert.AreEqual(2, array.IndexOf("c"));
            Assert.AreEqual(-1, array.IndexOf("z"));
        }

        [Test]
        public void Test_StreamRoundtrip()
        {
            Stream stream = "hello".Streamify();
            Assert.AreEqual("hello", stream.Stringify());
        }

        [Test]
        public void Test_GetValues()
        {
            CollectionAssert.AreEqual(new[] { DayOfWeek.Sunday, DayOfWeek.Monday, DayOfWeek.Tuesday,
                DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday },
                TypeExtensions.GetValues<DayOfWeek>());
        }

        [Test]
        public void Test_InheritanceChecks()
        {
            Assert.IsTrue(typeof(string).IsDerivedFrom(typeof(object)));
            Assert.IsTrue(typeof(List<int>).IsImplementingInterface(typeof(IEnumerable<int>)));
            Assert.IsTrue(typeof(List<int>).IsDerivedFromOrImplements(typeof(IEnumerable<int>)));
            Assert.IsFalse(typeof(int).IsDerivedFrom(typeof(string)));
        }

        [Test]
        public void Test_ShuffleKeepsElements()
        {
            int[] array = { 1, 2, 3, 4, 5, 6, 7, 8 };
            array.Shuffle();
            Array.Sort(array);
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7, 8 }, array);
        }

        // D40 fix: Shuffle uses the shared seeded engine, so the same seed
        // produces the same permutation
        [Test]
        public void Test_Shuffle_Seeded()
        {
            int[] a = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            int[] b = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            RandomHelper.RandSeed = 4242;
            RandomHelper.Randomize();
            a.Shuffle();

            RandomHelper.RandSeed = 4242;
            RandomHelper.Randomize();
            b.Shuffle();

            CollectionAssert.AreEqual(a, b);
        }

        // D33 fix: the passed comparer drives both the sort and the dedup
        [Test]
        public void Test_RemoveDuplicates_Comparer()
        {
            var list = new List<string> { "A", "a", "B" };
            list.RemoveDuplicates(StringComparer.OrdinalIgnoreCase);
            // List.Sort is not stable, so either "A" or "a" may survive the tie
            Assert.AreEqual(2, list.Count);
            Assert.IsTrue(list.Any(x => string.Equals(x, "a", StringComparison.OrdinalIgnoreCase)));
            Assert.IsTrue(list.Contains("B"));
        }
    }
}
