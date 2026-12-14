using DeluxeAuto.Models;
using DeluxeAuto.Services;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;

namespace DeluxeAuto
{
    public static class DisplayExtensions
    {
        private static readonly CultureInfo En = CultureInfo.GetCultureInfo("en-US");

        public static string GetDisplayName(this Enum value)
        {
            var member = value.GetType().GetMember(value.ToString()).FirstOrDefault();
            return member?.GetCustomAttribute<DisplayAttribute>()?.GetName() ?? value.ToString();
        }

        public static string ToMoney(this decimal value) =>
            RentalRules.CurrencySymbol + value.ToString(value % 1 == 0 ? "N0" : "N2", En);

        public static string DaysLabel(this int days) => days == 1 ? "1 day" : $"{days} days";

        public static string ToDisplayDate(this DateTime date) => date.ToString("dd MMM yyyy", En);

        public static string ToDisplayDateTime(this DateTime date) => date.ToString("dd MMM yyyy, HH:mm", En);

        public static string GetCssClass(this RentalStatus status) => status switch
        {
            RentalStatus.New => "status-new",
            RentalStatus.Processing => "status-processing",
            RentalStatus.Confirmed => "status-confirmed",
            RentalStatus.Rejected => "status-rejected",
            RentalStatus.Active => "status-active",
            RentalStatus.Completed => "status-completed",
            RentalStatus.Cancelled => "status-cancelled",
            _ => string.Empty
        };
    }
}
