using DeluxeAuto.Services;
using DeluxeAuto.UITests.Infrastructure;
using DeluxeAuto.UITests.Pages;
using DeluxeAuto.UITests.Steps;

namespace DeluxeAuto.UITests.Tests
{
    public class CartTests : BaseTest
    {
        private readonly CustomerSteps _steps;
        private readonly DateTime _startDate = UiTestData.RandomFutureStart();

        public CartTests()
        {
            _steps = new CustomerSteps(Driver);
        }

        private DateTime EndDate => _startDate.AddDays(UiTestData.DefaultRentalDays);

        /// <summary>
        /// Комплексний сценарій кошика: те саме авто на дати, що перетинаються, не додається вдруге —
        /// користувач повертається на сторінку авто з помилкою, а в кошику залишається одна позиція.
        /// </summary>
        [Fact]
        public void Cart_SameCarForOverlappingDates_IsRejectedAndCartKeepsOneLine()
        {
            var cart = _steps.AddFirstFreeCarToCart(_startDate, EndDate);
            string carName = Assert.Single(cart.CarNames);

            var details = _steps.SearchFreeCars(_startDate.AddDays(1), EndDate.AddDays(1)).AddToCartExpectingRejection(carName);

            Assert.True(details.HasErrorNotification);
            Assert.Equal(carName, details.Title);
            Assert.Equal(1, details.CartItemCount);
            Assert.Single(new CartPage(Driver).Open().CarNames);
        }

        /// <summary>
        /// Комплексний сценарій кошика: три різні авто додаються, 
        /// четверте відхиляється правилом "не більше трьох авто в одному оформленні", кількість у кошику не змінюється.
        /// </summary>
        [Fact]
        public void Cart_FourthCarInOneRental_IsRejectedByMaxCarsRule()
        {
            for (int index = 0; index < RentalRules.MaxCarsPerRental; index++)
            {
                _steps.SearchFreeCars(_startDate, EndDate).AddToCart(index);
            }

            var cart = new CartPage(Driver).Open();

            Assert.Equal(RentalRules.MaxCarsPerRental, cart.LineCount);
            Assert.Equal(RentalRules.MaxCarsPerRental, cart.CarNames.Distinct().Count());

            var details = _steps.SearchFreeCars(_startDate, EndDate).AddToCartExpectingRejection(RentalRules.MaxCarsPerRental);

            Assert.True(details.HasErrorNotification);
            Assert.Equal(RentalRules.MaxCarsPerRental, details.CartItemCount);
        }

        /// <summary>
        /// Перевіряє, що після видалення єдиної позиції кошик показується порожнім, а лічильник у шапці зникає.
        /// </summary>
        [Fact]
        public void Cart_RemoveOnlyLine_ShowsEmptyCart()
        {
            var cart = _steps.AddFirstFreeCarToCart(_startDate, EndDate).RemoveLine(0);

            Assert.True(cart.IsEmpty);
            Assert.Equal(0, cart.CartItemCount);
        }

        /// <summary>
        /// Перевіряє, що неавторизований відвідувач при оформленні перенаправляється на сторінку входу.
        /// </summary>
        [Fact]
        public void Checkout_AnonymousVisitor_IsRedirectedToLogin()
        {
            var login = _steps.AddFirstFreeCarToCart(_startDate, EndDate).ProceedToCheckoutAsGuest();

            Assert.True(login.IsLoginFormShown);
            Assert.Contains(LoginPage.RelativeUrl, login.CurrentUrl, StringComparison.OrdinalIgnoreCase);
        }
    }
}
