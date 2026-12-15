using System;
using NUnit.Framework;

namespace BSLib
{
    [TestFixture]
    public class EnumSetMoreTests
    {
        private enum Fruit { Apple = 0, Pear = 1, Plum = 2, Cherry = 3 }

        [Test]
        public void Test_IncludeExcludeContains()
        {
            var set = EnumSet<Fruit>.Create(Fruit.Apple, Fruit.Plum);
            Assert.AreEqual(2, Count(set));
            Assert.IsTrue(set.Contains(Fruit.Apple));
            Assert.IsTrue(set.Contains(Fruit.Plum));
            Assert.IsFalse(set.Contains(Fruit.Pear));
            Assert.IsFalse(set.IsEmpty());

            set.Exclude(Fruit.Apple);
            Assert.IsFalse(set.Contains(Fruit.Apple));
            Assert.AreEqual(1, Count(set));

            set.Include(Fruit.Apple);
            Assert.IsTrue(set.Contains(Fruit.Apple));
        }

        [Test]
        public void Test_ContainsAllHasIntersect()
        {
            var set = EnumSet<Fruit>.Create(Fruit.Apple, Fruit.Plum);
            Assert.IsTrue(set.ContainsAll(Fruit.Apple));
            Assert.IsTrue(set.ContainsAll(Fruit.Apple, Fruit.Plum));
            Assert.IsFalse(set.ContainsAll(Fruit.Apple, Fruit.Pear));
            Assert.IsFalse(set.ContainsAll());

            Assert.IsTrue(set.HasIntersect(Fruit.Pear, Fruit.Plum));
            Assert.IsFalse(set.HasIntersect(Fruit.Pear, Fruit.Cherry));
        }

        [Test]
        public void Test_Operators()
        {
            var set1 = EnumSet<Fruit>.Create(Fruit.Apple, Fruit.Pear);
            var set2 = EnumSet<Fruit>.Create(Fruit.Pear, Fruit.Plum);

            var union = set1 + set2;
            Assert.AreEqual(3, Count(union));

            var diff = set1 - set2;
            Assert.IsTrue(diff.Contains(Fruit.Apple));
            Assert.IsFalse(diff.Contains(Fruit.Pear));

            var inter = set1 * set2;
            Assert.AreEqual(1, Count(inter));
            Assert.IsTrue(inter.Contains(Fruit.Pear));
        }

        [Test]
        public void Test_ComparisonAndClone()
        {
            var set1 = EnumSet<Fruit>.Create(Fruit.Apple);
            var set2 = EnumSet<Fruit>.Create(Fruit.Apple);
            var set3 = EnumSet<Fruit>.Create(Fruit.Pear);

            Assert.IsTrue(set1 == set2);
            Assert.IsFalse(set1 == set3);
            Assert.IsTrue(set1.Equals(set2));
            Assert.AreEqual(set1.GetHashCode(), set2.GetHashCode());

            EnumSet<Fruit> clone = set1.Clone();
            Assert.IsTrue(clone == set1);

            set2.Clear();
            Assert.IsTrue(set2.IsEmpty());
        }

        [Test]
        public void Test_ToString()
        {
            var set = EnumSet<Fruit>.Create(Fruit.Plum);
            string str = set.ToString();
            Assert.AreEqual(64, str.Length);
            Assert.AreEqual('1', str[str.Length - 1 - 2]);
        }

        private static int Count(EnumSet<Fruit> set)
        {
            int count = 0;
            foreach (Fruit fruit in TypeExtensions.GetValues<Fruit>()) {
                if (set.Contains(fruit)) count++;
            }
            return count;
        }

        // D20 fix: an EnumSet covers 64 flags; values outside 0..63 are rejected
        // explicitly instead of throwing a confusing OverflowException (values
        // 64..255 used to) or silently aliasing onto lower bits (values above 63)
        [Test]
        public void Test_LargeEnumValue()
        {
            Assert.Throws(typeof(ArgumentOutOfRangeException), () => {
                var set = new EnumSet<DayOfWeek>();
                set.Include((DayOfWeek)256);
            });
            Assert.Throws(typeof(ArgumentOutOfRangeException), () => {
                var set = EnumSet<DayOfWeek>.Create((DayOfWeek)64);
            });
        }
    }
}
