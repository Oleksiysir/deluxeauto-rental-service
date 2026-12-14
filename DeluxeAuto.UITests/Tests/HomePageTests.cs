using DeluxeAuto.Services;
using DeluxeAuto.UITests.Infrastructure;
using DeluxeAuto.UITests.Pages;

namespace DeluxeAuto.UITests.Tests
{
    public class HomePageTests : BaseTest
    {
        /// <summary>
        /// Перевіряє, що шкала знижок на головній сторінці містить крок без знижки і крок для кожного порогу,
        /// а найбільша знижка відповідає правилам прокату.
        /// </summary>
        [Fact]
        public void HomePage_DiscountScale_ShowsStepForEveryDiscountTier()
        {
            var home = new HomePage(Driver).Open();
            string maxDiscountLabel = UiTestData.DiscountLabelPrefix + RentalRules.DiscountTiers.Max(t => t.Percent) + UiTestData.PercentSign;

            Assert.Equal(RentalRules.DiscountTiers.Length + 1, home.DiscountStepCount);
            Assert.Contains(maxDiscountLabel, home.DiscountPercentLabels);
        }
    }
}
