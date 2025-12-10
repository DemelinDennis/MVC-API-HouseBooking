using DAL.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Xml.Linq;

namespace HouseBooking.MVC.Models
{
    public class BookingViewModel
    {
        public int Id { get; set; }
        [Display(Name = "Accommodation")]
        public int AccommodationId { get; set; }
        [Display(Name = "Aankom moment")]
        public DateTime ArrivalDate { get; set; }
        [Display(Name = "Vertrek")]
        public DateTime DapartureDate { get; set; }
        [Display(Name = "Booking Status")]
        public BookingStatusEnum BookingStatus { get; set; }
        [Display(Name = "Totaal prijs")]
        public double TotalPrice { get; set; }
        [Display(Name = "UserId")]
        public string UserId { get; set; } = null!;
        public AccommodationType AccommodationType { get; set; }
        public BookingViewModel() { }
        public BookingViewModel(Booking booking) 
        { 
            Id= booking.Id;
            BookingStatus = booking.BookingStatus;
            TotalPrice = booking.TotalPrice;
            UserId = booking.UserId;
            AccommodationId= booking.AccommodationId;
            ArrivalDate= booking.ArrivalDate;
            DapartureDate = booking.DapartureDate;
        }
    }
}
