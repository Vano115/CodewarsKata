using CodewarsKata;
namespace Kata.Tests
{
    [TestClass]
    public class HumanReadableDurationFormatTest
    {
        [TestMethod]
        public void basicTests()
        {
            Assert.AreEqual("now", HumanReadableDurationFormat.formatDuration(0));
            Assert.AreEqual("2 minutes", HumanReadableDurationFormat.formatDuration(120));
            Assert.AreEqual("1 hour, 1 minute and 2 seconds", HumanReadableDurationFormat.formatDuration(3662));
            Assert.AreEqual("182 days, 1 hour, 44 minutes and 40 seconds", HumanReadableDurationFormat.formatDuration(15731080));
            Assert.AreEqual("4 years, 68 days, 3 hours and 4 minutes", HumanReadableDurationFormat.formatDuration(132030240));
            Assert.AreEqual("3 years, 85 days, 1 hour, 9 minutes and 26 seconds", HumanReadableDurationFormat.formatDuration(101956166));
            Assert.AreEqual("4 years, 68 days, 3 hours and 4 minutes", HumanReadableDurationFormat.formatDuration(132030240));
        }
    }
}
