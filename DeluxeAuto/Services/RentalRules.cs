namespace DeluxeAuto.Services
{
    public record DiscountStep(int FromDays, int? ToDays, int Percent);

    public static class RentalRules
    {
        public const int MinRentalDays = 1;
        public const int MaxRentalDays = 30;

        public const int MaxDaysInAdvance = 180;

        public const int MaxCarsPerRental = 3;

        public const int MinDriverAgeAbsolute = 18;

        public const decimal LateFeeMultiplier = 1.5m;

        public const string CurrencySymbol = "₴";

        public static readonly TimeSpan QueueDelay = TimeSpan.FromSeconds(4);

        public static readonly TimeSpan ProcessingDelay = TimeSpan.FromSeconds(10);

        public static readonly HashSet<string> BlacklistedLicenses = new(StringComparer.OrdinalIgnoreCase)
        {
            "AB000000",
            "XX123456"
        };

        public static readonly (int FromDays, int Percent)[] DiscountTiers =
        {
            (14, 15),
            (7, 10),
            (3, 5)
        };

        public static IReadOnlyList<DiscountStep> GetDiscountSteps()
        {
            var tiers = DiscountTiers.OrderBy(t => t.FromDays).ToList();
            var steps = new List<DiscountStep>
            {
                new(MinRentalDays, tiers.Count > 0 ? tiers[0].FromDays - 1 : null, 0)
            };

            for (int i = 0; i < tiers.Count; i++)
            {
                int? toDays = i + 1 < tiers.Count ? tiers[i + 1].FromDays - 1 : null;
                steps.Add(new DiscountStep(tiers[i].FromDays, toDays, tiers[i].Percent));
            }

            return steps;
        }

        public static int GetDays(DateTime startDate, DateTime endDate) => (endDate.Date - startDate.Date).Days;

        public static int GetDiscountPercent(int days)
        {
            foreach (var tier in DiscountTiers)
            {
                if (days >= tier.FromDays) return tier.Percent;
            }
            return 0;
        }

        public static int FullYearsBetween(DateTime from, DateTime to)
        {
            int years = to.Year - from.Year;
            if (to.Date < from.Date.AddYears(years)) years--;
            return years;
        }
    }
}
