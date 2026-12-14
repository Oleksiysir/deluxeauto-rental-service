namespace DeluxeAuto.Models
{
    public class CarClassRepository : ICarClassRepository
    {
        private readonly DeluxeAutoDbContext _carRentalDbContext;

        public CarClassRepository(DeluxeAutoDbContext carRentalDbContext)
        {
            _carRentalDbContext = carRentalDbContext;
        }

        public IEnumerable<CarClass> AllCarClasses => _carRentalDbContext.CarClasses.OrderBy(c => c.CarClassId);
    }
}
