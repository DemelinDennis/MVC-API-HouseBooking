using System;
using System.Collections.Generic;

namespace DAL.Entities
{
    public partial class Accommodation
    {
        public Accommodation()
        {
            Bookings = new HashSet<Booking>();
        }

        public int Id { get; set; }
        public int AccommodationTypeId { get; set; }
        public int AccommodationNumber { get; set; }

        public virtual AccommodationType AccommodationType { get; set; } = null!;
        public virtual ICollection<Booking> Bookings { get; set; }
    }
}
