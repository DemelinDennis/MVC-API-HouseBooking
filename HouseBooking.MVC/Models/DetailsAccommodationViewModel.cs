using DAL.Entities;

namespace HouseBooking.MVC.Models
{
	public class DetailsAccommodationViewModel
	{
		public int Id { get; set; }
		public int AccommodationTypeId { get; set; }
		public int AccommodationNumber { get; set; }
		public AccommodationTypeViewModel AccommodationTypeViewModel { get; set; }

		public DetailsAccommodationViewModel() { }
		public DetailsAccommodationViewModel(Accommodation acc)
		{
			Id = acc.Id;
			AccommodationTypeId = acc.AccommodationTypeId;
			AccommodationNumber = acc.AccommodationNumber;
			AccommodationTypeViewModel = new AccommodationTypeViewModel(acc.AccommodationType);
		}
	}
}
