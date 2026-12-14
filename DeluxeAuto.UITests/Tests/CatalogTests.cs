using DeluxeAuto.UITests.Infrastructure;
using DeluxeAuto.UITests.Pages;

namespace DeluxeAuto.UITests.Tests
{
    public class CatalogTests : BaseTest
    {
        /// <summary>
        /// Перевіряє фільтр автопарку за класом: заголовок змінюється, показуються лише авто класу Business,
        /// а лічильник збігається з кількістю рядків.
        /// </summary>
        [Fact]
        public void Fleet_FilterByBusinessClass_ShowsOnlyBusinessCars()
        {
            var fleet = new CarListPage(Driver).Open().FilterByClass(UiTestData.BusinessClass);

            Assert.Equal(UiTestData.BusinessClass, fleet.Title);
            Assert.NotEmpty(fleet.CarClassPlates);
            Assert.All(fleet.CarClassPlates, plate => Assert.Equal(UiTestData.BusinessClass, plate));
            Assert.Equal(fleet.RowCount, fleet.ShownCountLabel);
        }

        /// <summary>
        /// Перевіряє миттєвий пошук (Blazor): за запитом "toy" у нижньому регістрі показуються лише авто Toyota.
        /// </summary>
        [Fact]
        public void Search_ByMakeFragment_ShowsOnlyMatchingCars()
        {
            var search = new SearchPage(Driver).Open().SearchFor(UiTestData.SearchQuery);

            Assert.NotEmpty(search.ResultNames);
            Assert.All(search.ResultNames, name => Assert.StartsWith(UiTestData.SearchExpectedBrand, name));
        }

        /// <summary>
        /// Перевіряє, що для авто на обслуговуванні замість калькулятора показується блок "недоступно" без кнопки бронювання.
        /// </summary>
        [Fact]
        public void CarDetails_OutOfServiceCar_ShowsUnavailableBlockInsteadOfCalculator()
        {
            var details = new CarListPage(Driver).Open().OpenCar(UiTestData.OutOfServiceCar).WaitForCalculator();

            Assert.Equal(UiTestData.OutOfServiceCar, details.Title);
            Assert.True(details.IsUnavailableBlockShown);
            Assert.False(details.HasAddToCartButton);
        }
    }
}
