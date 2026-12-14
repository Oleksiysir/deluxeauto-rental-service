namespace DeluxeAuto.UITests.Infrastructure
{
    public static class UiTestData
    {
        public const string CalculatorCar = "Toyota Corolla";
        public const string OutOfServiceCar = "Skoda Fabia";
        public const string BusinessClass = "Business";
        public const string SearchQuery = "toy";
        public const string SearchExpectedBrand = "Toyota";
        public const string CustomerPassword = "Test123!";
        public const string CustomerEmailDomain = "deluxeauto.test";
        public const string CustomerEmailPrefix = "ui";
        public const int CustomerEmailUniqueLength = 12;
        public const string DiscountLabelPrefix = "\u2212";
        public const string PercentSign = "%";

        public const int ShortRentalDays = 2;
        public const int DefaultRentalDays = 3;
        public const int WeekRentalDays = 7;
        public const int WeekDiscountPercent = 10;
        public const int FirstDiscountDays = 3;

        public const int MinStartOffsetDays = 30;
        public const int MaxStartOffsetDays = 150;

        public static string NewCustomerEmail()
        {
            string uniquePart = Guid.NewGuid().ToString("N")[..CustomerEmailUniqueLength];
            return $"{CustomerEmailPrefix}-{uniquePart}@{CustomerEmailDomain}";
        }

        public static DateTime RandomFutureStart() =>
            DateTime.Today.AddDays(Random.Shared.Next(MinStartOffsetDays, MaxStartOffsetDays));
    }
}
