using DeluxeAuto.Services;

namespace DeluxeAuto.UITests.Infrastructure
{
    public record DriverProfile(
        string FirstName,
        string LastName,
        DateTime BirthDate,
        string LicenseNumber,
        DateTime LicenseIssueDate,
        string Phone)
    {
        private const string DefaultFirstName = "Olena";
        private const string DefaultLastName = "Kovalenko";
        private const string DefaultPhone = "+380671112233";
        private const string LicensePrefix = "UA";
        private const int AdultAge = 30;
        private const int AdultExperience = 10;
        private const int UnderageAge = 19;
        private const int UnderageExperience = 2;
        private const int LicenseDigitsMin = 100000;
        private const int LicenseDigitsMax = 999999;

        public static DriverProfile Adult() => new(
            DefaultFirstName,
            DefaultLastName,
            DateTime.Today.AddYears(-AdultAge),
            UniqueLicense(),
            DateTime.Today.AddYears(-AdultExperience),
            DefaultPhone);

        public static DriverProfile Underage() => Adult() with
        {
            BirthDate = DateTime.Today.AddYears(-UnderageAge),
            LicenseIssueDate = DateTime.Today.AddYears(-UnderageExperience)
        };

        public static DriverProfile WithBlacklistedLicense() => Adult() with
        {
            LicenseNumber = RentalRules.BlacklistedLicenses.First()
        };

        private static string UniqueLicense() => LicensePrefix + Random.Shared.Next(LicenseDigitsMin, LicenseDigitsMax);
    }
}
