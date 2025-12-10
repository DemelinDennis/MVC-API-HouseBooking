using System;
using System.Collections.Generic;

namespace DAL.Entities
{
    public partial class Booking
    {
        public Booking()
        {
            Options = new HashSet<Option>();
        }

        public int Id { get; set; }
        public int AccommodationId { get; set; }
        public DateTime ArrivalDate { get; set; }
        public DateTime DapartureDate { get; set; }
        public BookingStatusEnum BookingStatus { get; set; }
        public double TotalPrice { get; set; }
        public string UserId { get; set; } = null!;

        public virtual Accommodation Accommodation { get; set; } = null!;

        public virtual ICollection<Option> Options { get; set; }
    }
}
