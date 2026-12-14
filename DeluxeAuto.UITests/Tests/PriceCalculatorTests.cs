using DeluxeAuto.UITests.Infrastructure;
using DeluxeAuto.UITests.Pages;

namespace DeluxeAuto.UITests.Tests
{
    public class PriceCalculatorTests : BaseTest
    {
        /// <summary>
        /// Комплексний сценарій живого калькулятора (Blazor): при оренді на 7 днів з'являється знижка 10% і правильний підсумок,
        /// при 2 днях знижка зникає та з'являється підказка про поріг 3 дні, а в кошик потрапляє авто з тією ж сумою.
        /// </summary>
        [Fact]
        public void LiveCalculator_ChangingRentalLength_RecalculatesDiscountTotalAndCart()
        {
            var details = new CarListPage(Driver).Open().OpenCar(UiTestData.CalculatorCar).WaitForCalculator();
            decimal pricePerDay = details.PricePerDay;
            decimal weekTotal = pricePerDay * UiTestData.WeekRentalDays * (100 - UiTestData.WeekDiscountPercent) / 100m;
            decimal shortTotal = pricePerDay * UiTestData.ShortRentalDays;

            details.SetRentalDays(UiTestData.WeekRentalDays);

            Assert.True(details.HasDiscountLine);
            Assert.Contains(UiTestData.WeekDiscountPercent + UiTestData.PercentSign, details.DiscountLabelText);
            Assert.Equal(weekTotal, details.Total);

            details.SetRentalDays(UiTestData.ShortRentalDays);

            Assert.False(details.HasDiscountLine);
            Assert.Equal(shortTotal, details.Total);
            Assert.True(details.HasNextTierHint);
            Assert.Contains(UiTestData.FirstDiscountDays.DaysLabel(), details.NextTierHintText);

            var cart = details.AddToCart();

            Assert.Equal(UiTestData.CalculatorCar, Assert.Single(cart.CarNames));
            Assert.Equal(shortTotal, cart.Total);
        }
    }
}
