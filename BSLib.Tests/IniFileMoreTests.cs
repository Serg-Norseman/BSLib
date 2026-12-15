using System;
using NUnit.Framework;

namespace BSLib
{
    [TestFixture]
    public class IniFileMoreTests
    {
        [Test]
        public void Test_HexInt()
        {
            string fileName = TestStubs.GetTempFilePath("test_more.ini");

            using (var ini = new IniFile(fileName)) {
                ini.WriteString("sect", "hex", "0x1F");
                Assert.AreEqual(31, ini.ReadInteger("sect", "hex", 0));

                ini.WriteInteger("sect", "num", -42);
                Assert.AreEqual(-42, ini.ReadInteger("sect", "num", 0));
            }
        }

        [Test]
        public void Test_BoolAndString()
        {
            string fileName = TestStubs.GetTempFilePath("test_more.ini");

            using (var ini = new IniFile(fileName)) {
                ini.WriteBool("sect", "flag", true);
                Assert.IsTrue(ini.ReadBool("sect", "flag", false));

                ini.WriteString("sect", "text", "hello world");
                Assert.AreEqual("hello world", ini.ReadString("sect", "text", ""));

                Assert.AreEqual("fallback", ini.ReadString("sect", "missing", "fallback"));
                Assert.AreEqual(77, ini.ReadInteger("sect", "missing", 77));
            }
        }

        [Test]
        public void Test_Persistence()
        {
            string fileName = TestStubs.GetTempFilePath("test_more.ini");

            using (var ini = new IniFile(fileName)) {
                ini.WriteString("sect", "key", "value1");
            }

            // the second instance reads the file saved by the first one's Dispose
            using (var ini = new IniFile(fileName)) {
                Assert.AreEqual("value1", ini.ReadString("sect", "key", ""));
                ini.WriteString("sect", "key", "value2");
            }

            using (var ini = new IniFile(fileName)) {
                Assert.AreEqual("value2", ini.ReadString("sect", "key", ""));
            }
        }

        [Test]
        public void Test_DeleteKey()
        {
            string fileName = TestStubs.GetTempFilePath("test_more.ini");

            using (var ini = new IniFile(fileName)) {
                ini.WriteString("sect", "key", "value");
                ini.DeleteKey("sect", "key");
                Assert.AreEqual("def", ini.ReadString("sect", "key", "def"));
            }
        }

        // D31 fix: the section is fully unregistered; reads/writes for the
        // deleted name start a fresh section
        [Test]
        public void Test_DeleteSection()
        {
            string fileName = TestStubs.GetTempFilePath("test_more.ini");

            using (var ini = new IniFile(fileName)) {
                ini.WriteString("sect1", "key", "value");
                ini.WriteString("sect2", "key", "value");
                ini.DeleteSection("sect1");
                Assert.AreEqual("def", ini.ReadString("sect1", "key", "def"));
            }
        }

        // D30 fix: floats are written and read in the invariant culture;
        // the reader falls back to the current culture for legacy files
        [Test]
        public void Test_FloatRoundtrip_Portable()
        {
            string fileName = TestStubs.GetTempFilePath("test_more.ini");
            using (var ini = new IniFile(fileName)) {
                ini.WriteFloat("sect", "val", 8.5);
            }
            using (var ini = new IniFile(fileName)) {
                Assert.AreEqual(8.5, ini.ReadFloat("sect", "val", 0.0));
            }
        }
    }
}
