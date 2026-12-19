using GYM01.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace GymManagement.ViewModels.Trainer
{
    public class CreateTrainerViewModel
    {
        [Required(ErrorMessage = "Name is Required")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Name Must Be Between 3 and 50 chars")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain letters and spaces")]
        [Display(Name = "Full name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [StringLength(100, ErrorMessage = "Email can't be longer than 100 chars")]
        [EmailAddress(ErrorMessage = "Invalid Email format")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone is required")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone Number must be valid as egyptian numbers")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Date Of Birth is Required !")]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateOnly? DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        public Gender? Gender { get; set; }

        [Required(ErrorMessage = "Specialty is required")]
        [Display(Name = "Specialty")]
        public Specialities? Speciality { get; set; }

        [Required(ErrorMessage = "Building number is required")]
        [Range(1, 9999, ErrorMessage = "Building number must be between 1 and 9999")]
        [Display(Name = "Building No.")]
        public int? BuildingNumber { get; set; }

        [Required(ErrorMessage = "Street is required")]
        [StringLength(30, MinimumLength = 2, ErrorMessage = "Street must be between 2 and 30 chars")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Letters, numbers and spaces only")]
        public string Street { get; set; }

        [Required(ErrorMessage = "City is required")]
        [StringLength(30, MinimumLength = 2, ErrorMessage = "City must be between 2 and 30 chars")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Letters, numbers and spaces only")]
        public string City { get; set; }
    }
}