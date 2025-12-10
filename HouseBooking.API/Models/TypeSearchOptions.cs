namespace HouseBooking.API.Models
{
    public class TypeSearchOptions
    {
        public int? MinCapacity { get; set; }
        public double? MaxPrice { get; set; }
        public DateTime? ArrivalDate { get; set; }
        public DateTime? DapartureDate { get; set; }
    }
}
