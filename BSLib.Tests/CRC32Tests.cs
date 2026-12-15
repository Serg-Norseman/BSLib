using System.Text;
using NUnit.Framework;

namespace BSLib
{
    /// <summary>
    /// Note: BSLib.CRC32 implements a NON-standard variant (init 0, no final xor,
    /// standard reflected polynomial). It must never be "fixed" to standard CRC-32,
    /// because GEDKeeper stores proxy passwords seeded with CRC32.CrcStr("GEDKeeper").
    /// The values below are reference vectors for the current implementation.
    /// </summary>
    [TestFixture]
    public class CRC32Tests
    {
        [Test]
        public void Test_ReferenceVectors()
        {
            Assert.AreEqual(771566984u, CRC32.CrcBytes(Encoding.ASCII.GetBytes("123456789")));
            Assert.AreEqual(2742438547u, CRC32.CrcStr("GEDKeeper"));
        }

        [Test]
        public void Test_EmptyAndNull()
        {
            Assert.AreEqual(0u, CRC32.CrcBytes(new byte[0]));
            Assert.AreEqual(0u, CRC32.CrcBytes(null));
            Assert.AreEqual(0u, CRC32.CrcStr(""));
            Assert.AreEqual(0u, CRC32.CrcStr(null));
        }

        [Test]
        public void Test_Determinism()
        {
            string s = "test string 123";
            Assert.AreEqual(CRC32.CrcStr(s), CRC32.CrcStr(s));
        }
    }
}
