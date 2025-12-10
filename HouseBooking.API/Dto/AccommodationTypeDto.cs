using DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseBooking.API.Dto
{
    public class AccommodationTypeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public double BasePrice { get; set; }
        public int MaxCapacity { get; set; }
        public AccommodationTypeDto(AccommodationType accommodation)
        {
            Id = accommodation.Id;
            Name = accommodation.Name;
            Description = accommodation.Description;
            BasePrice= accommodation.BasePrice;
            MaxCapacity= accommodation.MaxCapacity;
        }

        public AccommodationTypeDto() { }
        public AccommodationType ToAccommodationType()
        {
            return new AccommodationType() { Id = Id, Name = Name, Description = Description, BasePrice = BasePrice, MaxCapacity = MaxCapacity };
        }
    }
}
