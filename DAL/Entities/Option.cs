using System;
using System.Collections.Generic;

namespace DAL.Entities
{
    public partial class Option
    {
        public Option()
        {
            Bookings = new HashSet<Booking>();
        }

        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public double Price { get; set; }

        public virtual ICollection<Booking> Bookings { get; set; }
    }
}
