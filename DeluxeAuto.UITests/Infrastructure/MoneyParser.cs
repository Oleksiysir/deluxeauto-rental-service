using System.Globalization;
using System.Text.RegularExpressions;

namespace DeluxeAuto.UITests.Infrastructure
{
    public static class MoneyParser
    {
        private const string ThousandsSeparator = ",";

        private static readonly Regex AmountPattern = new(@"\d[\d,]*(\.\d+)?", RegexOptions.Compiled);

        public static decimal Parse(string text)
        {
            var match = AmountPattern.Match(text);
            if (!match.Success)
            {
                throw new FormatException($"No amount found in '{text}'.");
            }
            return decimal.Parse(match.Value.Replace(ThousandsSeparator, string.Empty), CultureInfo.InvariantCulture);
        }
    }
}
