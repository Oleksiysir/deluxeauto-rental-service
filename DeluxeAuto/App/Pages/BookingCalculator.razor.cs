using DeluxeAuto.Models;
using DeluxeAuto.Services;
using Microsoft.AspNetCore.Components;

namespace DeluxeAuto.App.Pages
{
    public partial class BookingCalculator
    {
        [Parameter]
        public int CarId { get; set; }

        [Parameter]
        public string AntiforgeryFieldName { get; set; } = "__RequestVerificationToken";

        [Parameter]
        public string? AntiforgeryToken { get; set; }

        [Inject] public IServiceScopeFactory ScopeFactory { get; set; } = default!;
        [Inject] public IPricingService PricingService { get; set; } = default!;
        [Inject] public IDateTimeProvider Clock { get; set; } = default!;

        private Car? car;
        private PriceQuote? quote;
        private readonly List<string> errors = new();

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        private string MinStartDate => Clock.Today.ToString("yyyy-MM-dd");
        private string MinEndDate => StartDate.AddDays(1).ToString("yyyy-MM-dd");
        private string SimilarCarsUrl => "/car/list?carClass=" + Uri.EscapeDataString(car?.CarClass?.Name ?? "");

        private (int FromDays, int Percent)? NextTier =>
            quote is null
                ? null
                : RentalRules.DiscountTiers
                    .Where(t => t.FromDays > quote.Days && t.FromDays <= RentalRules.MaxRentalDays)
                    .OrderBy(t => t.FromDays)
                    .Select(t => ((int, int)?)t)
                    .FirstOrDefault();

        protected override void OnInitialized()
        {
            StartDate = Clock.Today.AddDays(1);
            EndDate = StartDate.AddDays(3);
            Recalculate();
        }

        private void Recalculate()
        {
            errors.Clear();
            quote = null;

            using var scope = ScopeFactory.CreateScope();
            car = scope.ServiceProvider.GetRequiredService<ICarRepository>().GetCarById(CarId);
            if (car is null) return;

            if (EndDate <= StartDate)
                EndDate = StartDate.AddDays(1);

            var rentalService = scope.ServiceProvider.GetRequiredService<IRentalService>();
            var validation = rentalService.ValidateBooking(car, StartDate, EndDate);
            if (!validation.Succeeded)
            {
                errors.AddRange(validation.Errors);
                return;
            }

            quote = PricingService.Calculate(car, StartDate, EndDate);
        }
    }
}
