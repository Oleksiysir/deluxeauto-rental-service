using DeluxeAuto.Services;
using System.Globalization;

namespace DeluxeAuto.ViewModels
{
    public record CalendarDay(DateTime Date, bool InMonth, bool IsPast, bool IsBusy, bool IsToday);

    public record CalendarMonth(DateTime FirstDay, IReadOnlyList<IReadOnlyList<CalendarDay>> Weeks)
    {
        public string Title => FirstDay.ToString("MMMM yyyy", CultureInfo.GetCultureInfo("en-US"));
    }

    public static class OccupancyCalendar
    {
        public static IReadOnlyList<CalendarMonth> BuildMonths(DateTime today, IEnumerable<BusyPeriod> busyPeriods, int monthCount)
        {
            var periods = busyPeriods.ToList();
            var first = new DateTime(today.Year, today.Month, 1);
            return Enumerable.Range(0, monthCount)
                .Select(i => BuildMonth(first.AddMonths(i), periods, today))
                .ToList();
        }

        public static CalendarMonth BuildMonth(DateTime anyDayInMonth, IReadOnlyCollection<BusyPeriod> busyPeriods, DateTime today)
        {
            today = today.Date;
            var firstDay = new DateTime(anyDayInMonth.Year, anyDayInMonth.Month, 1);
            var lastDay = firstDay.AddMonths(1).AddDays(-1);

            int offset = ((int)firstDay.DayOfWeek + 6) % 7;
            var cursor = firstDay.AddDays(-offset);

            var weeks = new List<IReadOnlyList<CalendarDay>>();
            while (cursor <= lastDay)
            {
                var week = new List<CalendarDay>();
                for (int i = 0; i < 7; i++)
                {
                    var date = cursor.AddDays(i);
                    bool inMonth = date.Month == firstDay.Month && date.Year == firstDay.Year;

                    bool busy = inMonth && busyPeriods.Any(p => p.StartDate.Date <= date && date < p.EndDate.Date);

                    week.Add(new CalendarDay(date, inMonth, date < today, busy, date == today));
                }
                weeks.Add(week);
                cursor = cursor.AddDays(7);
            }

            return new CalendarMonth(firstDay, weeks);
        }
    }
}
