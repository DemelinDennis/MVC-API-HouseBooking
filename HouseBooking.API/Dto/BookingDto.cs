using DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseBooking.API.Dto
{
    public class BookingDto
    {
        public int Id { get; set; }
        public DateTime ArrivalDate { get; set; }
        public DateTime DapartureDate { get; set; }        
        public bool IsCancelled { get; set; }
        public double TotalPrice { get; set; }
        public int Accommodation { get; set; }
        public BookingDto(Booking booking)
        {
            
        }

        public BookingDto() { }
    }
}
