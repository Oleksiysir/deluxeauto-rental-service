using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace DeluxeAuto.Models
{
    public class Rental
    {
        [BindNever]
        public int RentalId { get; set; }

        [BindNever]
        public string? UserId { get; set; }

        public List<RentalDetail>? RentalDetails { get; set; }

        [Required(ErrorMessage = "Please enter your first name")]
        [Display(Name = "First name")]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your last name")]
        [Display(Name = "Last name")]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your date of birth")]
        [Display(Name = "Date of birth")]
        [DataType(DataType.Date)]
        public DateTime? BirthDate { get; set; }

        [Required(ErrorMessage = "Please enter your driver license number")]
        [Display(Name = "Driver license number")]
        [StringLength(20, MinimumLength = 6, ErrorMessage = "The license number must be 6 to 20 characters long")]
        public string DriverLicenseNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter the license issue date")]
        [Display(Name = "License issue date")]
        [DataType(DataType.Date)]
        public DateTime? LicenseIssueDate { get; set; }

        [Required(ErrorMessage = "Please enter your phone number")]
        [StringLength(25)]
        [DataType(DataType.PhoneNumber)]
        [Display(Name = "Phone number")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your email")]
        [StringLength(50)]
        [EmailAddress(ErrorMessage = "The email address is not in a valid format")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Comment")]
        public string? Comment { get; set; }

        [BindNever, Precision(18, 2)]
        public decimal RentalTotal { get; set; }

        [BindNever, Precision(18, 2)]
        public decimal DepositTotal { get; set; }

        [BindNever, Precision(18, 2)]
        public decimal LateFee { get; set; }

        [BindNever]
        public DateTime CreatedAt { get; set; }

        [BindNever, StringLength(300)]
        public string? RejectionReason { get; set; }

        [BindNever]
        public RentalStatus Status { get; set; } = RentalStatus.New;

        [BindNever]
        public DateTime? ActualReturnDate { get; set; }

        public Rental CopyDriverDetails() => new()
        {
            FirstName = FirstName,
            LastName = LastName,
            BirthDate = BirthDate,
            DriverLicenseNumber = DriverLicenseNumber,
            LicenseIssueDate = LicenseIssueDate,
            PhoneNumber = PhoneNumber,
            Email = Email,
            Comment = Comment
        };

        public DateTime? EarliestStartDate => RentalDetails?.Min(d => (DateTime?)d.StartDate);

        public DateTime? EarliestEndDate => RentalDetails?.Min(d => (DateTime?)d.EndDate);
    }
}
