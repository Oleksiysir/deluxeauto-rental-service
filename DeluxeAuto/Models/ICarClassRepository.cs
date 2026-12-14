namespace DeluxeAuto.Models
{
    public interface ICarClassRepository
    {
        IEnumerable<CarClass> AllCarClasses { get; }
    }
}
