using DeluxeAuto.Models;
using DeluxeAuto.Services;

namespace DeluxeAuto.ViewModels
{
    public class CarDetailsViewModel
    {
        public const int CalendarMonths = 3;

        public Car Car { get; }
        public IReadOnlyList<CalendarMonth> Calendar { get; }

        public CarDetailsViewModel(Car car, IReadOnlyList<BusyPeriod> busyPeriods, DateTime today)
        {
            Car = car;
            Calendar = OccupancyCalendar.BuildMonths(today, busyPeriods, CalendarMonths);
        }
    }
}
