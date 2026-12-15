using System;
using NUnit.Framework;

namespace BSLib
{
    [TestFixture]
    public class ConvertHelperMoreTests
    {
        [Test]
        public void Test_ParseInt()
        {
            Assert.AreEqual(123, ConvertHelper.ParseInt("123", -1));
            Assert.AreEqual(-1, ConvertHelper.ParseInt("abc", -1));
            Assert.AreEqual(-1, ConvertHelper.ParseInt(null, -1));
            Assert.AreEqual(-1, ConvertHelper.ParseInt("", -1));
        }

        [Test]
        public void Test_ParseLong()
        {
            Assert.AreEqual(7000000000L, ConvertHelper.ParseLong("7000000000", 0));
            Assert.AreEqual(-1L, ConvertHelper.ParseLong("abc", -1));
        }

        [Test]
        public void Test_ParseFloat_Separator()
        {
            Assert.AreEqual(1.5, ConvertHelper.ParseFloat("1.5", 0.0));
            Assert.AreEqual(2.5, ConvertHelper.ParseFloat("2,5", 0.0, true));
            Assert.AreEqual(-1.0, ConvertHelper.ParseFloat("2,5", -1.0, false));
            Assert.AreEqual(-1.0, ConvertHelper.ParseFloat(null, -1.0));
        }

        [Test]
        public void Test_IsDigits()
        {
            Assert.IsTrue(ConvertHelper.IsDigits("12345"));
            Assert.IsFalse(ConvertHelper.IsDigits("12a45"));
            Assert.IsFalse(ConvertHelper.IsDigits(""));
            Assert.IsFalse(ConvertHelper.IsDigits(null));
            Assert.IsTrue(ConvertHelper.IsValidInt("0099"));
        }

        [Test]
        public void Test_IsLetterOrDigit()
        {
            Assert.IsTrue(ConvertHelper.IsLetterOrDigit('a'));
            Assert.IsTrue(ConvertHelper.IsLetterOrDigit('Z'));
            Assert.IsTrue(ConvertHelper.IsLetterOrDigit('5'));
            Assert.IsFalse(ConvertHelper.IsLetterOrDigit('-'));
            Assert.IsFalse(ConvertHelper.IsLetterOrDigit(' '));
        }

        [Test]
        public void Test_GetRome()
        {
            Assert.AreEqual("I", ConvertHelper.GetRome(1));
            Assert.AreEqual("IV", ConvertHelper.GetRome(4));
            Assert.AreEqual("IX", ConvertHelper.GetRome(9));
            Assert.AreEqual("XIV", ConvertHelper.GetRome(14));
            Assert.AreEqual("MCMXC", ConvertHelper.GetRome(1990));
            Assert.AreEqual("", ConvertHelper.GetRome(0));
            Assert.AreEqual("", ConvertHelper.GetRome(-5));
        }

        [Test]
        public void Test_HexRoundtrip()
        {
            byte[] data = { 0x00, 0x0F, 0xA5, 0xFF, 0x7B };
            string hex = ConvertHelper.BytesToHex(data);
            Assert.AreEqual("000FA5FF7B", hex);
            CollectionAssert.AreEqual(data, ConvertHelper.HexToBytes(hex));
        }

        [Test]
        public void Test_AdjustNumber()
        {
            Assert.AreEqual("007", ConvertHelper.AdjustNumber(7, 3));
            Assert.AreEqual("12345", ConvertHelper.AdjustNumber(12345, 3));
            Assert.AreEqual("--7", ConvertHelper.AdjustNumber(7, 3, '-'));
        }

        [Test]
        public void Test_CreateDefaultNumberFormat()
        {
            var format = ConvertHelper.CreateDefaultNumberFormat();
            Assert.AreEqual(".", format.NumberDecimalSeparator);
            Assert.AreEqual("", format.NumberGroupSeparator);
        }

        // D30 fix: ParseInt/ParseLong parse invariantly (a custom culture
        // NegativeSign no longer changes the result)
        [Test]
        public void Test_ParseInt_CustomNegativeSign()
        {
            var saved = System.Globalization.CultureInfo.CurrentCulture;
            try {
                var custom = (System.Globalization.CultureInfo)saved.Clone();
                custom.NumberFormat.NegativeSign = "\u2212";
                System.Globalization.CultureInfo.CurrentCulture = custom;
                Assert.AreEqual(-5, ConvertHelper.ParseInt("-5", 99));
            } finally {
                System.Globalization.CultureInfo.CurrentCulture = saved;
            }
        }
    }
}
