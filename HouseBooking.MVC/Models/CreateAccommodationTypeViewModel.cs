using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace HouseBooking.MVC.Models
{
    public class CreateAccommodationTypeViewModel
    {
        [Display(Name = "Type")]
        [Required(ErrorMessage = "Verplict een type naam te geven")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Verplict een beschrijving te geven")]
        [Display(Name = "Beschrijving")]
        public string Description { get; set; } = null!;

        [Required(ErrorMessage = "Verplict een basis prijs te geven")]
        [Display(Name = "Basis prijs")]
        public double BasePrice { get; set; }

        [Required(ErrorMessage = "Verplict een maximum capaciteit te geven")]
        [Display(Name = "Maximum capaciteit")]
        public int MaxCapacity { get; set; }
        [Required(ErrorMessage = "Verplict een img te geven")]
        [ValidateNever]
        [Display(Name = "Cover Image")]
        public IFormFile? ImageFile { get; set; }
        public string ImageUrl { get; set; } = null!;
        public CreateAccommodationTypeViewModel() { }
    }
}
