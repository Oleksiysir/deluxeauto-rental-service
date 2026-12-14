using DeluxeAuto.UITests.Infrastructure;
using DeluxeAuto.UITests.Pages;
using DeluxeAuto.UITests.Steps;

namespace DeluxeAuto.UITests.Tests
{
    public class SearchByDatesTests : BaseTest
    {
        /// <summary>
        /// Перевіряє, що пошук з датою повернення раніше дати отримання показує помилку і не показує результатів.
        /// </summary>
        [Fact]
        public void Availability_ReturnDateBeforePickupDate_ShowsDateError()
        {
            var startDate = UiTestData.RandomFutureStart();

            var results = new AvailabilityPage(Driver).Open().Search(startDate, startDate.AddDays(-UiTestData.DefaultRentalDays));

            Assert.NotEmpty(results.DateErrorMessages);
            Assert.False(results.HasResultsSummary);
        }

        /// <summary>
        /// Комплексний сценарій: пошук з головної сторінки на тиждень у класі Business.
        /// Перевіряє, що показуються лише вільні авто цього класу, кожне зі знижкою за тривалу оренду,
        /// і що результати впорядковані від найдешевшого.
        /// </summary>
        [Fact]
        public void SearchFromHomePage_WeekInBusinessClass_ShowsFreeBusinessCarsWithDiscountSortedByPrice()
        {
            var startDate = UiTestData.RandomFutureStart();

            var results = new HomePage(Driver).Open()
                .SearchFreeCars(startDate, startDate.AddDays(UiTestData.WeekRentalDays), UiTestData.BusinessClass);

            Assert.True(results.HasResultsSummary);
            Assert.NotEmpty(results.CarNames);
            Assert.All(results.CarClasses, carClass => Assert.Equal(UiTestData.BusinessClass, carClass));
            Assert.Equal(results.CarNames.Count, results.DiscountTagCount);
            Assert.Equal(results.TotalPrices.OrderBy(price => price), results.TotalPrices);
        }

        /// <summary>
        /// Комплексний сценарій доступності за датами: після бронювання авто не пропонується на дати, що перетинаються,
        /// але знову пропонується з дня повернення (інтервал [отримання; повернення)).
        /// </summary>
        [Fact]
        public void BookedCar_IsHiddenForOverlappingDates_AndOfferedFromReturnDay()
        {
            var steps = new CustomerSteps(Driver);
            var startDate = UiTestData.RandomFutureStart();
            var endDate = startDate.AddDays(UiTestData.DefaultRentalDays);
            steps.RegisterNewCustomer();
            string carName = steps.SearchFreeCars(startDate, endDate.AddDays(UiTestData.ShortRentalDays)).CarNames.First();

            var booking = steps.BookCar(startDate, endDate, DriverProfile.Adult(), carName);
            var overlapping = steps.SearchFreeCars(startDate.AddDays(1), endDate.AddDays(1));

            Assert.DoesNotContain(booking.CarName, overlapping.CarNames);

            var fromReturnDay = steps.SearchFreeCars(endDate, endDate.AddDays(UiTestData.ShortRentalDays));

            Assert.Contains(booking.CarName, fromReturnDay.CarNames);
        }
    }
}
