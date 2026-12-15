using System;
using System.IO;
using System.Text;
using NUnit.Framework;

namespace BSLib
{
    [TestFixture]
    public class CSVReaderMoreTests
    {
        [Test]
        public void Test_BasicRows()
        {
            using (CSVReader reader = CSVReader.CreateFromString("a,b,c\r\n1,2,3\r\n")) {
                var header = reader.ReadRow();
                // note: single-character strings are converted to char by ConvertString
                CollectionAssert.AreEqual(new object[] { 'a', 'b', 'c' }, header);

                var row = reader.ReadRow();
                Assert.AreEqual(3, row.Count);
                Assert.AreEqual(1, row[0]);
                Assert.AreEqual(2, row[1]);

                Assert.IsNull(reader.ReadRow()); // end of data
            }
        }

        [Test]
        public void Test_QuotedFields()
        {
            using (CSVReader reader = CSVReader.CreateFromString("x,\"quoted,comma\",\"double\"\"quote\"\r\n")) {
                var row = reader.ReadRow();
                Assert.AreEqual('x', row[0]);
                Assert.AreEqual("quoted,comma", row[1]);
                Assert.AreEqual("double\"quote", row[2]);
            }
        }

        [Test]
        public void Test_CustomSeparator()
        {
            using (CSVReader reader = CSVReader.CreateFromString("a;b;c\r\n", SEMICOLON)) {
                var row = reader.ReadRow();
                CollectionAssert.AreEqual(new object[] { 'a', 'b', 'c' }, row);
            }
        }

        [Test]
        public void Test_LF_Only()
        {
            using (CSVReader reader = CSVReader.CreateFromString(TestStubs.CSVData_LF)) {
                int rows = 0;
                while (reader.ReadRow() != null) rows++;
                Assert.AreEqual(5, rows);
            }
        }

        [Test]
        public void Test_TypedColumns()
        {
            using (CSVReader reader = CSVReader.CreateFromString("int,flt,txt\r\n42,2.5,abc\r\n")) {
                var table = reader.CreateDataTable(true);
                Assert.AreEqual(3, table.Columns.Count);
                Assert.AreEqual(1, table.Rows.Count);
                Assert.AreEqual(42, table.Rows[0][0]);
                Assert.AreEqual(2.5, table.Rows[0][1]);
                Assert.AreEqual("abc", table.Rows[0][2]);
            }
        }

        [Test]
        public void Test_FromFile()
        {
            string fileName = TestStubs.GetTempFilePath("test_more.csv");
            File.WriteAllText(fileName, "a,b\r\n1,2\r\n", Encoding.UTF8);

            var table = CSVReader.ReadCSVFile(fileName, Encoding.UTF8, true);
            Assert.AreEqual(2, table.Columns.Count);
            Assert.AreEqual(1, table.Rows.Count);
            Assert.AreEqual(2, table.Rows[0][1]);

            File.Delete(fileName);
        }

        // D34 fix: an unclosed quote raises FormatException instead of
        // crashing with ArgumentOutOfRangeException
        [Test]
        public void Test_UnclosedQuote()
        {
            using (CSVReader reader = CSVReader.CreateFromString("x,\"unclosed\r\n")) {
                Assert.Throws(typeof(FormatException), () => { reader.ReadRow(); });
            }
        }

        private const string SEMICOLON = CSVReader.SEMICOLON_SEPARATOR;
    }
}
