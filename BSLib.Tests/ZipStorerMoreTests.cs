using System;
using System.IO;
using System.Text;
using NUnit.Framework;

namespace BSLib
{
    [TestFixture]
    public class ZipStorerMoreTests
    {
        private static string GetTempZipPath()
        {
            return TestUtils.GetTempFilePath("test_more.zip");
        }

        [Test]
        public void Test_CreateOpenExtractRoundtrip()
        {
            string fileName = GetTempZipPath();
            byte[] payload = Encoding.UTF8.GetBytes("hello zip world");

            using (ZipStorer zip = ZipStorer.Create(fileName, "roundtrip test")) {
                using (var ms = new MemoryStream(payload)) {
                    zip.AddStream(ZipStorer.Compression.Deflate, "data/hello.txt", ms, new DateTime(2020, 1, 2, 3, 4, 5), "entry comment");
                }
            }

            using (ZipStorer zip = ZipStorer.Open(fileName, FileAccess.Read)) {
                var entries = zip.ReadCentralDir();
                Assert.AreEqual(1, entries.Count);
                Assert.AreEqual("data/hello.txt", entries[0].FilenameInZip);
                Assert.AreEqual((uint)payload.Length, entries[0].FileSize);

                using (var ms = new MemoryStream()) {
                    Assert.IsTrue(zip.ExtractStream(entries[0], ms));
                    CollectionAssert.AreEqual(payload, ms.ToArray());
                }

                ZipStorer.ZipFileEntry found = zip.FindFile("data/hello.txt");
                Assert.IsNotNull(found);
            }

            File.Delete(fileName);
        }

        [Test]
        public void Test_AddFileExtractFile()
        {
            string zipPath = GetTempZipPath();
            string srcFile = TestUtils.GetTempFilePath("zsmore_src.txt");
            string dstFile = TestUtils.GetTempFilePath("zsmore_dst.txt");
            File.WriteAllText(srcFile, "file content", Encoding.UTF8);

            using (ZipStorer zip = ZipStorer.Create(zipPath, "")) {
                zip.AddFile(ZipStorer.Compression.Store, srcFile, "stored.txt", null);
            }

            using (ZipStorer zip = ZipStorer.Open(zipPath, FileAccess.Read)) {
                ZipStorer.ZipFileEntry entry = zip.FindFile("stored.txt");
                Assert.IsNotNull(entry);
                Assert.IsTrue(zip.ExtractFile(entry, dstFile));
                Assert.AreEqual("file content", File.ReadAllText(dstFile, Encoding.UTF8));
            }

            File.Delete(zipPath);
            File.Delete(srcFile);
            File.Delete(dstFile);
        }

        [Test]
        public void Test_MultipleEntriesAndRemoveEntries()
        {
            string zipPath = GetTempZipPath();

            using (ZipStorer zip = ZipStorer.Create(zipPath, "")) {
                byte[] one = Encoding.ASCII.GetBytes("11111");
                byte[] two = Encoding.ASCII.GetBytes("2222222");
                zip.AddStream(ZipStorer.Compression.Store, "one.txt", new MemoryStream(one), new DateTime(2020, 1, 1), "");
                zip.AddStream(ZipStorer.Compression.Store, "two.txt", new MemoryStream(two), new DateTime(2020, 1, 1), "");
            }

            using (ZipStorer zip = ZipStorer.Open(zipPath, FileAccess.Read)) {
                Assert.AreEqual(2, zip.ReadCentralDir().Count);
            }

            using (ZipStorer zip = ZipStorer.Open(zipPath, FileAccess.ReadWrite)) {
                ZipStorer.ZipFileEntry entry = zip.FindFile("one.txt");
                ZipStorer updated = ZipStorer.RemoveEntries(zip, new System.Collections.Generic.List<ZipStorer.ZipFileEntry> { entry });
                Assert.IsNotNull(updated);
                updated.Close();
            }

            using (ZipStorer zip = ZipStorer.Open(zipPath, FileAccess.Read)) {
                var entries = zip.ReadCentralDir();
                Assert.AreEqual(1, entries.Count);
                Assert.AreEqual("two.txt", entries[0].FilenameInZip);
            }

            File.Delete(zipPath);
        }

        [Test]
        public void Test_StreamBackedZip()
        {
            byte[] payload = Encoding.UTF8.GetBytes("streamed");
            byte[] zipData;

            // note: ZipStorer.Close() disposes the stream it manages (by design),
            // so the source stream must not be reused afterwards
            using (var ms = new MemoryStream()) {
                using (ZipStorer zip = ZipStorer.Create(ms, "")) {
                    zip.AddStream(ZipStorer.Compression.Deflate, "s.txt", new MemoryStream(payload), new DateTime(2020, 1, 1), "");
                }
                zipData = ms.ToArray();
            }

            using (ZipStorer zip = ZipStorer.Open(new MemoryStream(zipData), FileAccess.Read)) {
                var entry = zip.FindFile("s.txt");
                Assert.IsNotNull(entry);
                using (var output = new MemoryStream()) {
                    Assert.IsTrue(zip.ExtractStream(entry, output));
                    CollectionAssert.AreEqual(payload, output.ToArray());
                }
            }
        }

        // D19 fix: null comparison is safe
        [Test]
        public void Test_EntryEqualsNull()
        {
            var entry = new ZipStorer.ZipFileEntry();
            Assert.IsFalse(entry.Equals(null));
        }

        // D17 fix: a truncated/corrupt entry reports failure instead of looping forever
        [Test]
        public void Test_ExtractStream_Truncated()
        {
            string fileName = GetTempZipPath();
            using (ZipStorer zip = ZipStorer.Create(fileName, "")) {
                zip.AddStream(ZipStorer.Compression.Store, "a.txt", new MemoryStream(new byte[64]), new DateTime(2020, 1, 1), "");
            }

            using (ZipStorer zip = ZipStorer.Open(fileName, FileAccess.Read)) {
                ZipStorer.ZipFileEntry entry = zip.FindFile("a.txt");
                entry.FileSize += 1000; // simulate data truncation
                Assert.IsFalse(zip.ExtractStream(entry, new MemoryStream()));
            }

            File.Delete(fileName);
        }

        // D18 fix: the default CP866/CP437 encodings resolve safely (UTF8 fallback)
        // when the CodePagesEncodingProvider is not registered on .NET Core / .NET 8
        [Test]
        public void Test_DefaultEncodingFallback()
        {
            byte[] payload = Encoding.UTF8.GetBytes("fallback check");
            using (var ms = new MemoryStream()) {
                using (ZipStorer zip = ZipStorer.Create(ms, "")) {
                    zip.AddStream(ZipStorer.Compression.Store, "f.txt", new MemoryStream(payload), new DateTime(2020, 1, 1), "");
                }
                using (ZipStorer zip = ZipStorer.Open(new MemoryStream(ms.ToArray()), FileAccess.Read)) {
                    Assert.IsNotNull(zip.FindFile("f.txt"));
                }
            }
        }
    }
}
