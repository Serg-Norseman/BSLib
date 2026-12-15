using System;
using System.Text;
using NUnit.Framework;

namespace BSLib
{
    [TestFixture]
    public class Hash32Tests
    {
        private static readonly byte[] Hello = Encoding.UTF8.GetBytes("hello");
        private static readonly byte[] Bytes64 = CreateBytes64();

        private static byte[] CreateBytes64()
        {
            var data = new byte[64];
            for (int i = 0; i < 64; i++) data[i] = (byte)i;
            return data;
        }

        [Test]
        public void Test_ReferenceVectors()
        {
            Assert.AreEqual(1335831723u, Hash32.HashFNV1a(Hello, 0, Hello.Length));
            Assert.AreEqual(1832519941u, Hash32.HashFNV1a(Bytes64, 0, 64));
            Assert.AreEqual(261238937u, Hash32.HashBernstein(Hello, 0, Hello.Length));
            Assert.AreEqual(1159847141u, Hash32.HashBernstein(Bytes64, 0, 64));
            Assert.AreEqual(792145550u, Hash32.HashBKDR(Hello, 0, Hello.Length));
            Assert.AreEqual(1578200864u, Hash32.HashBKDR(Bytes64, 0, 64));
            Assert.AreEqual(684824882u, Hash32.HashSDBM(Hello, 0, Hello.Length));
            Assert.AreEqual(2636054560u, Hash32.HashSDBM(Bytes64, 0, 64));
            Assert.AreEqual(213073391u, Hash32.HashDEK(Hello, 0, Hello.Length));
        }

        // HashBernstein (h*33+b) and HashDJB ((h<<5)+h+b) are the same recurrence.
        [Test]
        public void Test_Bernstein_Equals_DJB()
        {
            Assert.AreEqual(Hash32.HashBernstein(Hello, 0, Hello.Length), Hash32.HashDJB(Hello, 0, Hello.Length));
        }

        [Test]
        public void Test_IndexAndLength()
        {
            byte[] data = Encoding.UTF8.GetBytes("abcdef");
            Assert.AreEqual(Hash32.HashFNV1a(data, 2, 4), Hash32.HashFNV1a(Encoding.UTF8.GetBytes("cdef"), 0, 4));
        }

        [Test]
        public void Test_DEK_Slice_Equals_Standalone()
        {
            byte[] padded = new byte[8];
            Array.Copy(Hello, 0, padded, 3, Hello.Length);
            Assert.AreEqual(Hash32.HashDEK(Hello, 0, Hello.Length), Hash32.HashDEK(padded, 3, Hello.Length));
        }
    }
}
