using System.ComponentModel.DataAnnotations;

namespace DeluxeAuto.Models
{
    public enum Transmission
    {
        [Display(Name = "Manual")] Manual,
        [Display(Name = "Automatic")] Automatic
    }

    public enum FuelType
    {
        [Display(Name = "Petrol")] Petrol,
        [Display(Name = "Diesel")] Diesel,
        [Display(Name = "Hybrid")] Hybrid,
        [Display(Name = "Electric")] Electric
    }

    public enum RentalStatus
    {
        [Display(Name = "New")] New,
        [Display(Name = "Processing")] Processing,
        [Display(Name = "Confirmed")] Confirmed,
        [Display(Name = "Rejected")] Rejected,
        [Display(Name = "Active")] Active,
        [Display(Name = "Completed")] Completed,
        [Display(Name = "Cancelled")] Cancelled
    }
}
