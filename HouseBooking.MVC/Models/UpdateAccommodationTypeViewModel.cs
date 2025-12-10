using DAL.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Xml.Linq;

namespace HouseBooking.MVC.Models
{
    public class UpdateAccommodationTypeViewModel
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
        [NotMapped]
        [Display(Name = "Cover Image")]
        public IFormFile? ImageFile { get; set; }
        public string ImageUrl { get; set; } = null!;
        public UpdateAccommodationTypeViewModel() { }
        public UpdateAccommodationTypeViewModel(AccommodationType type)
        {
            Name = type.Name;
            Description = type.Description;
            BasePrice = type.BasePrice;
            MaxCapacity = type.MaxCapacity;
            if(type.ImageUrl != null) ImageUrl= type.ImageUrl;
        }
    }
}
