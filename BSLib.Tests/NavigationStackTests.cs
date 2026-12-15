using NUnit.Framework;

namespace BSLib
{
    [TestFixture]
    public class NavigationStackTests
    {
        [Test]
        public void Test_Navigation()
        {
            var stack = new NavigationStack<string>();

            Assert.IsNull(stack.Current);
            Assert.IsFalse(stack.CanBackward());
            Assert.IsFalse(stack.CanForward());

            stack.Current = "a";
            stack.Current = "b";
            stack.Current = "c";

            Assert.AreEqual("c", stack.Current);
            Assert.IsTrue(stack.CanBackward());
            Assert.IsFalse(stack.CanForward());

            Assert.AreEqual("b", stack.Back());
            Assert.AreEqual("b", stack.Current);
            Assert.IsTrue(stack.CanForward());

            Assert.AreEqual("c", stack.Next());
            Assert.AreEqual("c", stack.Current);
            Assert.IsFalse(stack.CanForward());

            Assert.AreEqual("b", stack.Back());
            Assert.AreEqual("a", stack.Back());
            Assert.IsNull(stack.Back()); // exhausted
            Assert.AreEqual("a", stack.Next());
        }

        [Test]
        public void Test_SameItemDoesNotPush()
        {
            var stack = new NavigationStack<string>();
            stack.Current = "a";
            stack.Current = "a";
            Assert.IsFalse(stack.CanBackward());
        }

        [Test]
        public void Test_SettingCurrentClearsForward()
        {
            var stack = new NavigationStack<string>();
            stack.Current = "a";
            stack.Current = "b";
            stack.Back();
            Assert.IsTrue(stack.CanForward());

            stack.Current = "c"; // new navigation point discards the forward branch
            Assert.IsFalse(stack.CanForward());
        }

        [Test]
        public void Test_Clear()
        {
            var stack = new NavigationStack<string>();
            stack.Current = "a";
            stack.Current = "b";
            stack.Clear();
            Assert.IsNull(stack.Current);
            Assert.IsFalse(stack.CanBackward());
            Assert.IsFalse(stack.CanForward());
        }
    }
}
