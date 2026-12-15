using NUnit.Framework;

namespace BSLib
{
    [TestFixture]
    public class EnumHelperTests
    {
        private enum State { Off, On, Error }

        [Test]
        public void Test_Parse()
        {
            Assert.AreEqual(State.On, EnumHelper.Parse<State>("On"));
            Assert.AreEqual(State.On, EnumHelper.Parse<State>("on", true));
        }

        [Test]
        public void Test_ParseDefault()
        {
            Assert.AreEqual(State.Error, EnumHelper.Parse<State>("zzz", false, State.Error));
            Assert.AreEqual(State.Off, EnumHelper.Parse<State>("", false, State.Off));
            Assert.AreEqual(State.On, EnumHelper.Parse<State>("On", false, State.Error));
        }
    }
}
