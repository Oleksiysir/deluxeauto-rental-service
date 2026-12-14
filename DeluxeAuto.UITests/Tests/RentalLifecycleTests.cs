using DeluxeAuto.Models;
using DeluxeAuto.UITests.Infrastructure;
using DeluxeAuto.UITests.Pages;
using DeluxeAuto.UITests.Steps;

namespace DeluxeAuto.UITests.Tests
{
    public class RentalLifecycleTests : BaseTest
    {
        private readonly CustomerSteps _steps;

        public RentalLifecycleTests()
        {
            _steps = new CustomerSteps(Driver);
        }

        /// <summary>
        /// Комплексний сценарій відмови клієнтом: підтверджену оренду клієнт скасовує до дня отримання,
        /// статус стає Cancelled, кнопка скасування зникає, а авто знову доступне на ці дати.
        /// </summary>
        [Fact]
        public void Rental_CancelledByCustomer_GetsCancelledStatusAndFreesCar()
        {
            var startDate = UiTestData.RandomFutureStart();
            var endDate = startDate.AddDays(UiTestData.DefaultRentalDays);
            _steps.RegisterNewCustomer();
            var booking = _steps.BookCar(startDate, endDate, DriverProfile.Adult());
            var rentals = new MyRentalsPage(Driver).Open().WaitForStatus(booking.RentalId, RentalStatus.Confirmed.GetDisplayName());

            Assert.True(rentals.CanCancel(booking.RentalId));

            rentals.Cancel(booking.RentalId);

            Assert.True(rentals.HasSuccessNotification);
            Assert.Equal(RentalStatus.Cancelled.GetDisplayName(), rentals.StatusOf(booking.RentalId));
            Assert.False(rentals.CanCancel(booking.RentalId));
            Assert.Contains(booking.CarName, _steps.SearchFreeCars(startDate, endDate).CarNames);
        }

        /// <summary>
        /// Комплексний сценарій видачі та повернення: оренда з сьогоднішнього дня підтверджується, у день отримання
        /// скасування недоступне, клієнт забирає авто (Active) і повертає його вчасно (Completed) без штрафу.
        /// </summary>
        [Fact]
        public void Rental_PickedUpAndReturnedOnTime_IsCompletedWithoutLateFee()
        {
            var today = DateTime.Today;
            _steps.RegisterNewCustomer();
            var booking = _steps.BookCar(today, today.AddDays(UiTestData.ShortRentalDays), DriverProfile.Adult());
            var rentals = new MyRentalsPage(Driver).Open().WaitForStatus(booking.RentalId, RentalStatus.Confirmed.GetDisplayName());

            Assert.True(rentals.CanPickUp(booking.RentalId));
            Assert.False(rentals.CanCancel(booking.RentalId));

            rentals.PickUp(booking.RentalId);

            Assert.Equal(RentalStatus.Active.GetDisplayName(), rentals.StatusOf(booking.RentalId));
            Assert.True(rentals.CanReturn(booking.RentalId));

            rentals.Return(booking.RentalId);

            Assert.Equal(RentalStatus.Completed.GetDisplayName(), rentals.StatusOf(booking.RentalId));
            Assert.True(rentals.HasReturnDate(booking.RentalId));
            Assert.False(rentals.HasLateFee(booking.RentalId));
        }
    }
}
