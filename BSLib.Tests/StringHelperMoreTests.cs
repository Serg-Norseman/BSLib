using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace BSLib
{
    [TestFixture]
    public class StringHelperMoreTests
    {
        [Test]
        public void Test_Repeat()
        {
            Assert.AreEqual("---", StringHelper.Repeat('-', 3));
            Assert.AreEqual("", StringHelper.Repeat('x', 0));
        }

        [Test]
        public void Test_SplitAndKeep()
        {
            var parts = new List<string>("a,b.c".SplitAndKeep(new[] { ',', '.' }));
            CollectionAssert.AreEqual(new[] { "a", ",", "b", ".", "c" }, parts);
        }

        [Test]
        public void Test_WordWrap()
        {
            var lines = StringHelper.WordWrap("The quick brown fox jumps over the lazy dog", 10);
            Assert.Greater(lines.Count, 1);
            foreach (string line in lines) {
                Assert.LessOrEqual(line.Length, 10);
            }
        }

        // D16 fix: a zero or negative line length is rejected instead of hanging
        [Test]
        public void Test_WordWrap_ZeroLength()
        {
            Assert.Throws(typeof(ArgumentOutOfRangeException), () => { StringHelper.WordWrap("abc def", 0); });
            Assert.Throws(typeof(ArgumentOutOfRangeException), () => { StringHelper.WordWrap("abc def", -1); });
        }

        [Test]
        public void Test_GetToken()
        {
            Assert.AreEqual("b", StringHelper.GetToken("a,b,c", ",", 2));
            Assert.AreEqual("", StringHelper.GetToken("a,,c", ",", 2)); // empty token
            Assert.AreEqual("", StringHelper.GetToken("a,b,c", ",", 5));
            Assert.AreEqual("", StringHelper.GetToken("", ",", 1));
        }

        // GetTokensCount counts separators (== tokens for non-empty input without
        // leading/trailing separators), empty tokens are counted as well.
        [Test]
        public void Test_GetTokensCount()
        {
            Assert.AreEqual(3, StringHelper.GetTokensCount("a,b,c", ","));
            Assert.AreEqual(3, StringHelper.GetTokensCount("a,,b", ","));
            Assert.AreEqual(0, StringHelper.GetTokensCount("", ","));
        }

        [Test]
        public void Test_UniformName()
        {
            Assert.AreEqual("Hello", StringHelper.UniformName("hello"));
            Assert.AreEqual("World", StringHelper.UniformName("WORLD"));
            Assert.IsNull(StringHelper.UniformName(""));
        }

        // D05 fix: invariant casing
        [Test]
        public void Test_UniformName_Turkish()
        {
            Assert.AreEqual("Image", StringHelper.UniformName("IMAGE"));
        }
    }
}
