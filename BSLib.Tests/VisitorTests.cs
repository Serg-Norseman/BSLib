using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace BSLib
{
    [TestFixture]
    public class VisitorTests
    {
        private class Node
        {
            public readonly string Name;
            public readonly List<Node> Children;

            public Node(string name, params Node[] children)
            {
                Name = name;
                Children = new List<Node>(children);
            }
        }

        private static readonly Node SampleTree =
            new Node("root",
                new Node("a",
                    new Node("a1"),
                    new Node("target")),
                new Node("b",
                    new Node("target"),
                    new Node("b2")));

        [Test]
        public void Test_Visit()
        {
            var visited = new List<string>();
            Visitor.Visit(SampleTree, (node) => visited.Add(node.Name), (node) => node.Children);
            CollectionAssert.AreEqual(new[] { "root", "a", "a1", "target", "b", "target", "b2" }, visited);
        }

        [Test]
        public void Test_Any()
        {
            Assert.IsTrue(Visitor.Any(SampleTree, (n) => n.Name == "b2", (n) => n.Children));
            Assert.IsFalse(Visitor.Any(SampleTree, (n) => n.Name == "zzz", (n) => n.Children));
        }

        [Test]
        public void Test_Select()
        {
            string result = Visitor.Select(SampleTree,
                (node) => node.Name,
                (parent, child) => { },
                (node) => node.Children);
            Assert.AreEqual("root", result);
        }

        [Test]
        public void Test_Where()
        {
            // build a filtered copy keeping only nodes named "target" or having such descendants
            Node filtered = Visitor.Where(SampleTree,
                (n) => n.Name == "target" || n.Name == "root" || n.Name == "a" || n.Name == "b",
                (parent, child) => parent.Children.Add(child),
                (parent, child) => parent.Children.Remove(child),
                (n) => n.Children);

            Assert.IsNotNull(filtered);
            Assert.AreEqual(2, filtered.Children.Count);
            Assert.AreEqual(1, filtered.Children[0].Children.Count);
        }

        [Test]
        public void Test_WhereRootFiltered()
        {
            Assert.Throws(typeof(InvalidOperationException), () => {
                Visitor.Where(SampleTree,
                    (n) => false,
                    (parent, child) => { },
                    (parent, child) => { },
                    (n) => n.Children);
            });
        }
    }
}
