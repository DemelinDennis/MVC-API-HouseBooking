using DAL.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Xml.Linq;

namespace HouseBooking.MVC.Models
{
    public class AccommodationViewModel
	{
        [NotMapped]
        public List<DetailsAccommodationViewModel> DetailsAccommodationViewModels { get; set; }
        [Required(ErrorMessage = "Verplict een type te selecteren")]
        [Display(Name = "Type")]
        public int SelectedTypeId { get; set; }
        [NotMapped]
		public IEnumerable<SelectListItem> Types { get; set; }
        [Required(ErrorMessage = "Verplict een huisnummer te geven")]
        [Display(Name = "Huisnummer")]
        public int AccommodationNumber { get; set; }

        public AccommodationViewModel() { }
    }
}
