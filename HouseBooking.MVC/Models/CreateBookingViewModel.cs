using DAL.Entities;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Xml.Linq;

namespace HouseBooking.MVC.Models
{
    public class CreateBookingViewModel
    {
        [Display(Name = "Accommodation")]
		[ValidateNever]
		public int AccommodationId { get; set; }
        [Required(ErrorMessage = "Verplict een start datum te geven")]
        [Display(Name = "Aankom moment")]
        public DateTime ArrivalDate { get; set; }
        [Required(ErrorMessage = "Verplict een eind datum te geven")]
        [Display(Name = "Vertrek")]
        public DateTime DapartureDate { get; set; }
		[ValidateNever]
		[Display(Name = "Totaal prijs")]
        public double TotalPrice { get; set; }
		[ValidateNever]
		[Display(Name = "UserId")]
        public string UserId { get; set; } = null!;
        [Required]
        public int SelectedTypeId { get; set; }
        [ValidateNever]
        public IEnumerable<SelectListItem> Types { get; set; }
    }
}
