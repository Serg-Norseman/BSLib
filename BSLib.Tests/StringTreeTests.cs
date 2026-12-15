using System;
using NUnit.Framework;

namespace BSLib
{
    [TestFixture]
    public class StringTreeTests
    {
        [Test]
        public void Test_SimpleTree()
        {
            StringNode root = new StringNode() { Value = "root" };
            StringNode a = new StringNode() { Value = "a" };
            StringNode b = new StringNode() { Value = "b" };
            root.Children.Add(a);
            root.Children.Add(b);
            a.Children.Add(new StringNode() { Value = "a1" });

            string tree = StringTree.Create(root, (n) => n.Value, (n) => n.Children);
            StringAssert.Contains("root", tree);
            StringAssert.Contains("a1", tree);
            StringAssert.Contains("└", tree);
        }

        [Test]
        public void Test_EmptyChildren()
        {
            StringNode root = new StringNode() { Value = "only" };
            string tree = StringTree.Create(root, (n) => n.Value, (n) => n.Children);
            Assert.AreEqual("only" + Environment.NewLine, tree);
        }
    }
}
