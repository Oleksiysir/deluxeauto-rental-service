using DeluxeAuto.Services;

namespace DeluxeAuto.UnitTests.Infrastructure
{
    public static class ClockFactory
    {
        public static Mock<IDateTimeProvider> Create() => Create(TestDates.Now);

        public static Mock<IDateTimeProvider> Create(DateTime now)
        {
            var clock = new Mock<IDateTimeProvider>();
            clock.SetupGet(c => c.Now).Returns(now);
            clock.SetupGet(c => c.Today).Returns(now.Date);
            return clock;
        }
    }
}
