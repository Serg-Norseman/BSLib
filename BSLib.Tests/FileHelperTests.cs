using System;
using NUnit.Framework;

namespace BSLib
{
    [TestFixture]
    public class FileHelperTests
    {
        [Test]
        public void Test_Common()
        {
            Assert.AreEqual("", FileHelper.GetFileExtension("testfile"));
            Assert.AreEqual(".ext", FileHelper.GetFileExtension("testfile.eXt"));

            Assert.IsFalse(FileHelper.IsRemovableDrive(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)));
        }

        [TestCase(0, ExpectedResult = "0 B")]
        [TestCase(1, ExpectedResult = "1 B")]
        [TestCase(1000, ExpectedResult = "1000 B")]
        [TestCase(1500000, ExpectedResult = "1.43 MB")]
        [TestCase(2254857830, ExpectedResult = "2.1 GB")]
        [TestCase(10606877842382992, ExpectedResult = "9.42 PB")]
        public string Test_FileSizeToStr(long size)
        {
            return FileHelper.FileSizeToStr(size);
        }
    }
}
