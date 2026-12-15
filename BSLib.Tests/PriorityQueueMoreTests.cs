using System;
using NUnit.Framework;

namespace BSLib
{
    [TestFixture]
    public class PriorityQueueMoreTests
    {
        private class Item : IComparable<Item>
        {
            public readonly int Priority;
            public readonly string Tag;

            public Item(int priority, string tag)
            {
                Priority = priority;
                Tag = tag;
            }

            public int CompareTo(Item other)
            {
                return Priority.CompareTo(other.Priority);
            }
        }

        [Test]
        public void Test_Order()
        {
            var queue = new PriorityQueue<Item>(10);
            queue.Add(new Item(5, "five"));
            queue.Add(new Item(1, "one"));
            queue.Add(new Item(3, "three"));

            Assert.AreEqual(3, queue.Size());
            Assert.AreEqual("one", queue.Poll().Tag);
            Assert.AreEqual("three", queue.Poll().Tag);
            Assert.AreEqual("five", queue.Poll().Tag);
            Assert.IsTrue(queue.Empty);
        }

        // Equal priorities preserve insertion order (FIFO on ties).
        [Test]
        public void Test_FifoOnEqualPriority()
        {
            var queue = new PriorityQueue<Item>(10);
            queue.Add(new Item(1, "first"));
            queue.Add(new Item(1, "second"));
            queue.Add(new Item(1, "third"));

            Assert.AreEqual("first", queue.Poll().Tag);
            Assert.AreEqual("second", queue.Poll().Tag);
            Assert.AreEqual("third", queue.Poll().Tag);
        }

        [Test]
        public void Test_Capacity()
        {
            var queue = new PriorityQueue<Item>(2);
            Assert.IsFalse(queue.Full);
            Assert.IsTrue(queue.Add(new Item(1, "a")));
            Assert.IsTrue(queue.Add(new Item(2, "b")));
            Assert.IsTrue(queue.Full);
            Assert.IsFalse(queue.Add(new Item(3, "c")));
            Assert.AreEqual(2, queue.Size());
        }

        [Test]
        public void Test_EmptyPeekPoll()
        {
            var queue = new PriorityQueue<Item>(10);
            Assert.IsNull(queue.Peek());
            Assert.IsNull(queue.Poll());
        }

        [Test]
        public void Test_ContainsAndClear()
        {
            var queue = new PriorityQueue<Item>(10);
            Item item = new Item(1, "a");
            queue.Add(item);
            Assert.IsTrue(queue.Contains(item));

            queue.Clear();
            Assert.IsTrue(queue.Empty);
            Assert.IsFalse(queue.Contains(item));
        }
    }
}
