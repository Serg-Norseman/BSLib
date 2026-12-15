using System;
using NUnit.Framework;

namespace BSLib
{
    [TestFixture]
    public class BitHelperMoreTests
    {
        [Test]
        public void Test_BitOperations()
        {
            int mask = 0;

            mask = BitHelper.SetBit(mask, 3);
            Assert.IsTrue(BitHelper.IsSetBit(mask, 3));
            Assert.IsFalse(BitHelper.IsSetBit(mask, 2));

            mask = BitHelper.SetBit(mask, 0);
            Assert.IsTrue(BitHelper.IsSetBit(mask, 0));
            Assert.AreEqual(9, mask); // bits 0 and 3

            mask = BitHelper.UnsetBit(mask, 3);
            Assert.IsFalse(BitHelper.IsSetBit(mask, 3));
            Assert.IsTrue(BitHelper.IsSetBit(mask, 0));
        }

        [Test]
        public void Test_ToByte()
        {
            Assert.AreEqual(1, BitHelper.ToByte(true));
            Assert.AreEqual(0, BitHelper.ToByte(false));
        }

        // GetShortLo/GetShortHi were moved here from Algorithms (2026-12-11),
        // see BSLib.MIGRATION.md.
        [Test]
        public void Test_GetShortLoHi()
        {
            Assert.AreEqual(0x34, BitHelper.GetShortLo(0x1234));
            Assert.AreEqual(0x12, BitHelper.GetShortHi(0x1234));
            Assert.AreEqual(0xFF, BitHelper.GetShortLo(0xABFF));
            Assert.AreEqual(0xAB, BitHelper.GetShortHi(0xABFF));
        }
    }
}
