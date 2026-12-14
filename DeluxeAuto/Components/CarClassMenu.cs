using DeluxeAuto.Models;
using Microsoft.AspNetCore.Mvc;

namespace DeluxeAuto.Components
{
    public class CarClassMenu : ViewComponent
    {
        private readonly ICarClassRepository _carClassRepository;

        public CarClassMenu(ICarClassRepository carClassRepository)
        {
            _carClassRepository = carClassRepository;
        }

        public IViewComponentResult Invoke()
        {
            return View(_carClassRepository.AllCarClasses);
        }
    }
}
