namespace DeluxeAuto.UnitTests.Infrastructure
{
    public static class TestDates
    {
        public static readonly DateTime Today = new(2027, 3, 15);

        public static readonly DateTime Now = Today.AddHours(12);

        public static DateTime Tomorrow => Today.AddDays(1);

        public static DateTime Yesterday => Today.AddDays(-1);

        public static DateTime DaysFromToday(int days) => Today.AddDays(days);
    }
}
