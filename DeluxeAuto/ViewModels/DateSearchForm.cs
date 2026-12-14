namespace DeluxeAuto.ViewModels
{
    public record DateSearchForm(DateTime StartDate, DateTime EndDate, string? CarClass, IReadOnlyList<string> ClassNames);

    public record ClassTile(DeluxeAuto.Models.CarClass CarClass, int CarsAvailable, decimal? MinPrice);
}
