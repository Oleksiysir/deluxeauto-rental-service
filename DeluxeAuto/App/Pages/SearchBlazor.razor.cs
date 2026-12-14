using DeluxeAuto.Models;
using Microsoft.AspNetCore.Components;

namespace DeluxeAuto.App.Pages
{
    public partial class SearchBlazor
    {
        public const int MinQueryLength = 2;

        public string SearchText = "";
        public List<Car> FilteredCars { get; set; } = new List<Car>();

        [Inject]
        public IServiceScopeFactory ScopeFactory { get; set; } = default!;

        private void Search()
        {
            FilteredCars.Clear();
            if (SearchText.Trim().Length >= MinQueryLength)
            {
                using var scope = ScopeFactory.CreateScope();
                var cars = scope.ServiceProvider.GetRequiredService<ICarRepository>();
                FilteredCars = cars.SearchCars(SearchText).OrderBy(c => c.PricePerDay).ToList();
            }
        }
    }
}
