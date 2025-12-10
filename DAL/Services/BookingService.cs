using DAL.Entities;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Services
{
    public class BookingService : IBookingService
    {
        private AccommodationDBContext _context;
        public BookingService(AccommodationDBContext context)
        {
            _context = context;
        }
        public void Add(Booking model)
        {
            _context.Add<Booking>(model);
            _context.SaveChanges();
        }

        public List<Booking> GetAll()
        {
            return _context.Bookings.ToList();
        }
        public List<Booking> GetAllByDate(DateTime startDate, DateTime endDate)
        {
            return _context.Bookings.Where(b => (b.ArrivalDate <= endDate && b.DapartureDate >= startDate)).ToList();
        }

        public Booking GetById(int id)
        {
            Booking booking = _context.Find<Booking>(id);
            return booking;
        }

        public void CancelById(int id)
        {
            Booking model = GetById(id);
            model.BookingStatus = BookingStatusEnum.CANCELLED;
            _context.Bookings.Update(model);
            _context.SaveChanges();
        }
    }
}
