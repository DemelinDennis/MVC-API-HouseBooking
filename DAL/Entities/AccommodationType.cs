using System;
using System.Collections.Generic;

namespace DAL.Entities
{
    public partial class AccommodationType
    {
        public AccommodationType()
        {
            Accommodations = new HashSet<Accommodation>();
        }

        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public double BasePrice { get; set; }
        public int MaxCapacity { get; set; }
        public string ImageUrl { get; set; } = null!;

        public virtual ICollection<Accommodation> Accommodations { get; set; }
    }
}
