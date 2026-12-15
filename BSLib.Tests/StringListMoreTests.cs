using System;
using NUnit.Framework;

namespace BSLib
{
    [TestFixture]
    public class StringListMoreTests
    {
        [Test]
        public void Test_AddDeleteIndexOf()
        {
            var list = new StringList();
            list.Add("alpha");
            list.Add("beta");
            list.Add("gamma");

            Assert.AreEqual(3, list.Count);
            Assert.AreEqual(1, list.IndexOf("beta"));
            Assert.AreEqual(-1, list.IndexOf("delta"));

            list.Delete(1);
            Assert.AreEqual(2, list.Count);
            Assert.AreEqual(-1, list.IndexOf("beta"));
        }

        [Test]
        public void Test_CaseInsensitiveSearch()
        {
            var list = new StringList();
            list.Add("Alpha");
            list.Add("BETA");
            Assert.AreEqual(0, list.IndexOf("alpha"));
            Assert.AreEqual(1, list.IndexOf("beta"));

            list.CaseSensitive = true;
            Assert.AreEqual(-1, list.IndexOf("alpha"));
            Assert.AreEqual(0, list.IndexOf("Alpha"));
        }

        [Test]
        public void Test_Sorted()
        {
            var list = new StringList();
            list.Sorted = true;
            list.Add("delta");
            list.Add("alpha");
            list.Add("charlie");

            CollectionAssert.AreEqual(new[] { "alpha", "charlie", "delta" }, list.ToArray());

            // DuplicateSolve.Ignore: adding an existing string returns its index
            int idx = list.Add("alpha");
            Assert.AreEqual(0, idx);
            Assert.AreEqual(3, list.Count);
        }

        [Test]
        public void Test_InsertObjectGetSetObject()
        {
            var list = new StringList();
            list.InsertObject(0, "one", 1);
            list.InsertObject(1, "two", 2);

            Assert.AreEqual(2, list.GetObject(1));
            list.SetObject(1, 22);
            Assert.AreEqual(22, list.GetObject(1));
        }

        [Test]
        public void Test_Text()
        {
            var list = new StringList();
            list.Text = "one\r\ntwo";
            Assert.AreEqual(2, list.Count);
            Assert.AreEqual("one\r\ntwo", list.Text);

            list = new StringList();
            list.AddMultiline("a\r\nb\r\nc");
            Assert.AreEqual(3, list.Count);
        }

        // D09 fix: an empty trailing segment adds no line (Delphi semantics)
        [Test]
        public void Test_Text_EmptyAndTrailingBreak()
        {
            var list = new StringList();
            list.Text = "";
            Assert.AreEqual(0, list.Count);

            list = new StringList();
            list.Text = "a\r\n";
            Assert.AreEqual(1, list.Count);
            Assert.AreEqual("a", list[0]);
        }

        [Test]
        public void Test_BeginEndUpdate()
        {
            var list = new StringList();
            int changing = 0, changed = 0;
            list.OnChanging += delegate { changing++; };
            list.OnChange += delegate { changed++; };

            // the "begin" notification fires immediately at BeginUpdate
            list.BeginUpdate();
            Assert.AreEqual(1, changing);
            Assert.AreEqual(0, changed);

            list.Add("a");
            list.Add("b");
            Assert.AreEqual(1, changing);
            Assert.AreEqual(0, changed);

            // and the "end" notification fires at the balanced EndUpdate
            list.EndUpdate();
            Assert.AreEqual(1, changing);
            Assert.AreEqual(1, changed);
        }

        // D06 fix: OnChange/OnChanging are true multicast events now
        [Test]
        public void Test_MulticastEvents()
        {
            var list = new StringList();
            int first = 0, second = 0;
            list.OnChange += delegate { first++; };
            list.OnChange += delegate { second++; };
            list.Add("x");
            Assert.AreEqual(1, first);
            Assert.AreEqual(1, second);
        }

        // D07 fix: a stray EndUpdate without a matching BeginUpdate is ignored
        [Test]
        public void Test_UnbalancedEndUpdate()
        {
            var list = new StringList();
            int changed = 0;
            list.OnChange += delegate { changed++; };

            list.EndUpdate();
            list.EndUpdate();
            list.BeginUpdate();
            list.EndUpdate();

            list.Add("x");
            // one change from the balanced Begin/End pair, one from the Add;
            // the stray EndUpdate calls had no effect (D07 fix)
            Assert.AreEqual(2, changed);
        }

        // D08 fix: toggling CaseSensitive re-sorts a sorted list
        [Test]
        public void Test_CaseSensitiveToggleOnSorted()
        {
            var list = new StringList(new[] { "b", "B", "a" }) { CaseSensitive = true };
            list.Sorted = true;
            list.CaseSensitive = false;
            Assert.GreaterOrEqual(list.IndexOf("b"), 0);
        }
    }
}
