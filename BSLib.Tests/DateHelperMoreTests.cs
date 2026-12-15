using NUnit.Framework;

namespace BSLib
{
    [TestFixture]
    public class DateHelperMoreTests
    {
        [Test]
        public void Test_IsLeapYear()
        {
            Assert.IsTrue(DateHelper.IsLeapYear(2000));
            Assert.IsTrue(DateHelper.IsLeapYear(2024));
            Assert.IsFalse(DateHelper.IsLeapYear(1900));
            Assert.IsFalse(DateHelper.IsLeapYear(2023));
            Assert.IsFalse(DateHelper.IsLeapYear(2100));
        }

        [Test]
        public void Test_DaysInMonth()
        {
            Assert.AreEqual(28, DateHelper.DaysInMonth(2023, 2));
            Assert.AreEqual(29, DateHelper.DaysInMonth(2024, 2));
            Assert.AreEqual(31, DateHelper.DaysInMonth(2023, 1));
            Assert.AreEqual(30, DateHelper.DaysInMonth(2023, 4));
            Assert.AreEqual(31, DateHelper.DaysInMonth(2023, 12));
        }

        [Test]
        public void Test_DaysBetween()
        {
            Assert.AreEqual(10, DateHelper.DaysBetween(new System.DateTime(2020, 1, 1), new System.DateTime(2020, 1, 11)));
            Assert.AreEqual(-10, DateHelper.DaysBetween(new System.DateTime(2020, 1, 11), new System.DateTime(2020, 1, 1)));
        }
    }
}
