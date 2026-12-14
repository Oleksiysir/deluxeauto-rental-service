using DeluxeAuto.Models;
using Microsoft.AspNetCore.Components;

namespace DeluxeAuto.App.Pages
{
    public partial class CarCard
    {
        [Parameter]
        public Car? Car { get; set; }
    }
}
