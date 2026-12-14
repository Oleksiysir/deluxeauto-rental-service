using DeluxeAuto.Models;
using DeluxeAuto.Services;

namespace DeluxeAuto.ViewModels
{
    public class HomeViewModel
    {
        public DateSearchForm Search { get; }
        public IReadOnlyList<PopularCar> Popular { get; }
        public IReadOnlyList<ClassTile> ClassTiles { get; }
        public IReadOnlyList<DiscountStep> DiscountSteps { get; }

        public HomeViewModel(DateSearchForm search, IReadOnlyList<PopularCar> popular,
            IReadOnlyList<ClassTile> classTiles, IReadOnlyList<DiscountStep> discountSteps)
        {
            Search = search;
            Popular = popular;
            ClassTiles = classTiles;
            DiscountSteps = discountSteps;
        }
    }
}
