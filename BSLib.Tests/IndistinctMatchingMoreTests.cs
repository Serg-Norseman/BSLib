using NUnit.Framework;

namespace BSLib
{
    [TestFixture]
    public class IndistinctMatchingMoreTests
    {
        [Test]
        public void Test_Levenshtein()
        {
            Assert.AreEqual(0, IndistinctMatching.LevenshteinDistance("kitten", "kitten"));
            Assert.AreEqual(3, IndistinctMatching.LevenshteinDistance("kitten", "sitting"));
            Assert.AreEqual(1, IndistinctMatching.LevenshteinDistance("abc", "abd"));
            Assert.AreEqual(5, IndistinctMatching.LevenshteinDistance("", "hello"));
            Assert.AreEqual(5, IndistinctMatching.LevenshteinDistance("hello", ""));
        }

        [Test]
        public void Test_DamerauLevenshtein()
        {
            Assert.AreEqual(0, IndistinctMatching.DamerauLevenshteinDistance("abc", "abc"));
            // transposition costs 1
            Assert.AreEqual(1, IndistinctMatching.DamerauLevenshteinDistance("ab", "ba"));
            Assert.AreEqual(1, IndistinctMatching.DamerauLevenshteinDistance("abcd", "acbd"));
        }

        [Test]
        public void Test_GetSimilarity()
        {
            Assert.AreEqual(1.0f, IndistinctMatching.GetSimilarity("test", "test"));
            Assert.AreEqual(0.0f, IndistinctMatching.GetSimilarity("aaa", "bbb"), 0.001f);
            Assert.AreEqual(0.8f, IndistinctMatching.GetSimilarity("hello", "helo"), 0.001f);
        }

        // D32 fix: nulls are treated as empty strings
        [Test]
        public void Test_NullArguments()
        {
            Assert.AreEqual(3, IndistinctMatching.LevenshteinDistance(null, "abc"));
        }
    }
}
