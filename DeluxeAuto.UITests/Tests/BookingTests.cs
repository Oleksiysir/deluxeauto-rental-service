using DeluxeAuto.Models;
using DeluxeAuto.UITests.Infrastructure;
using DeluxeAuto.UITests.Pages;
using DeluxeAuto.UITests.Steps;

namespace DeluxeAuto.UITests.Tests
{
    public class BookingTests : BaseTest
    {
        private readonly CustomerSteps _steps;
        private readonly DateTime _startDate = UiTestData.RandomFutureStart();

        public BookingTests()
        {
            _steps = new CustomerSteps(Driver);
        }

        /// <summary>
        /// Комплексний сценарій оформлення та автоматичної обробки: новий клієнт бронює авто на тиждень,
        /// заявка з'являється в статусі New/Processing, автоматично стає Confirmed, а сума оренди дорівнює сумі в кошику.
        /// </summary>
        [Fact]
        public void Booking_AdultDriver_IsConfirmedAutomaticallyWithCartPrice()
        {
            var pendingStatuses = new[] { RentalStatus.New.GetDisplayName(), RentalStatus.Processing.GetDisplayName() };
            _steps.RegisterNewCustomer();

            var booking = _steps.BookCar(_startDate, _startDate.AddDays(UiTestData.WeekRentalDays), DriverProfile.Adult());
            var rentals = new MyRentalsPage(Driver).Open();

            Assert.Equal(1, rentals.RentalCount);
            Assert.Contains(rentals.StatusOf(booking.RentalId), pendingStatuses);

            rentals.WaitForStatus(booking.RentalId, RentalStatus.Confirmed.GetDisplayName());

            Assert.Equal(booking.CartTotal, rentals.RentalTotalOf(booking.RentalId));
            Assert.True(rentals.CanCancel(booking.RentalId));
            Assert.False(rentals.CanPickUp(booking.RentalId));
        }

        /// <summary>
        /// Комплексний сценарій автоматичної обробки: посвідчення зі стоп-листа — заявка відхиляється з причиною,
        /// її не можна скасувати, а авто знову доступне на ці дати.
        /// </summary>
        [Fact]
        public void Booking_BlacklistedLicense_IsRejectedWithReasonAndCarIsFreed()
        {
            var endDate = _startDate.AddDays(UiTestData.DefaultRentalDays);
            _steps.RegisterNewCustomer();

            var booking = _steps.BookCar(_startDate, endDate, DriverProfile.WithBlacklistedLicense());
            var rentals = new MyRentalsPage(Driver).Open().WaitForStatus(booking.RentalId, RentalStatus.Rejected.GetDisplayName());

            Assert.False(string.IsNullOrWhiteSpace(rentals.NoteOf(booking.RentalId)));
            Assert.False(rentals.CanCancel(booking.RentalId));
            Assert.Contains(booking.CarName, _steps.SearchFreeCars(_startDate, endDate).CarNames);
        }

        /// <summary>
        /// Комплексний сценарій перевірки водія: водію 19 років — форма оформлення показує помилку вимог до віку/стажу,
        /// оренда не створюється, а авто залишається в кошику.
        /// </summary>
        [Fact]
        public void Booking_UnderageDriver_ShowsDriverErrorAndIsNotPlaced()
        {
            _steps.RegisterNewCustomer();

            var checkout = _steps.AddFirstFreeCarToCart(_startDate, _startDate.AddDays(UiTestData.DefaultRentalDays))
                .ProceedToCheckout()
                .FillDriver(DriverProfile.Underage())
                .PlaceBookingExpectingErrors();

            Assert.NotEmpty(checkout.ValidationErrorMessages);
            Assert.True(checkout.HasErrorNotification);
            Assert.Equal(1, checkout.CartItemCount);
            Assert.True(new MyRentalsPage(Driver).Open().IsEmpty);
        }
    }
}
