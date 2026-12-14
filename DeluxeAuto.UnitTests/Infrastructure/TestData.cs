using DeluxeAuto.Services;

namespace DeluxeAuto.UnitTests.Infrastructure
{
    public static class TestUsers
    {
        public const string OwnerId = "owner-user-id";
    }

    public static class TestLicenses
    {
        public const string Valid = "CD123456";

        public static string Blacklisted => RentalRules.BlacklistedLicenses.First();
    }

    public static class TestCarClasses
    {
        public const int EconomyId = 1;
        public const string Economy = "Economy";
        public const int BusinessId = 3;
        public const string Business = "Business";
    }

    public static class TestDrivers
    {
        public const string FirstName = "Ivan";
        public const string LastName = "Petrenko";
        public const string Phone = "+380501234567";
        public const string Email = "ivan.petrenko@example.com";
        public const int AdultAgeYears = 30;
        public const int ExperiencedYears = 10;
    }
}
