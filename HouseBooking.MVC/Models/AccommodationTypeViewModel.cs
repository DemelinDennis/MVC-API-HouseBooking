using DAL.Entities;
using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace HouseBooking.MVC.Models
{
    public class AccommodationTypeViewModel
    {
        public int Id { get; set; }
        [Display(Name = "Type")]
        public string Name { get; set; } = null!;
        [Display(Name = "Beschrijving")]
        public string Description { get; set; } = null!;
        [Display(Name = "Basis prijs")]
        public double BasePrice { get; set; }
        [Display(Name = "Maximum capaciteit")]
        public int MaxCapacity { get; set; }
        [Display(Name = "Aflbeelding")]
        public string ImageUrl { get; set; } = null!;

        public AccommodationTypeViewModel() { }
        public AccommodationTypeViewModel(AccommodationType type)
        {
            Id = type.Id;
            Name = type.Name;
            Description = type.Description;
            BasePrice = type.BasePrice;
            MaxCapacity = type.MaxCapacity;
            ImageUrl = type.ImageUrl;
        }
    }
}
