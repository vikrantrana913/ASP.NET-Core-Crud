using System.ComponentModel.DataAnnotations;

namespace CoreCrudProject.Models
{
    public class CandidateDbModel
    {
        public int CandidateId { get; set; }

        [Required(ErrorMessage = "Full Name is required")]
        [Display(Name = "Full Name")]
        public string? FullName { get; set; }

        [Required(ErrorMessage = "Contact Number is required")]
        [Display(Name = "Contact Number")]
        public string? ContactNumber { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [Display(Name = "Email")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Country is required")]
        [Display(Name = "Country")]
        public int CountryId { get; set; }

        public string? Countryname { get; set; }

        [Required(ErrorMessage = "State is required")]
        [Display(Name = "State")]
        public int StateId { get; set; }

        public string? Statename { get; set; }

        [Required(ErrorMessage = "City is required")]
        [Display(Name = "City")]
        public int CityId { get; set; }

        public string? Cityname { get; set; }

        [Required(ErrorMessage = "Date of Birth is required")]
        [Display(Name = "Date of Birth")]
        public DateTime Dob { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        [Display(Name = "Gender")]
        public string? Gender { get; set; }

        public bool Python { get; set; }

        public bool Java { get; set; }

    
        [Display(Name = "Photo")]
        public IFormFile? Photo { get; set; }

        public string? PhotoPath { get; set; }

        public string? Skills { get; set; }

    }

    public class Country
    {
        public int CountryId { get; set; }

        public string? CountryName { get; set; }

    }

    public class State
    {
        public int StateId { get; set; }
        public string? StateName { get; set; }
        public int CountryId { get; set; }
    }

    public class City
    {
        public int CityId { get; set; }

        public string? CityName { get; set; }

        public int StateId { get; set; }
    }
 }
