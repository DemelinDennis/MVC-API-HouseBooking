using DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IBookingService
    {
        public List<Booking> GetAll();
        public Booking GetById(int id);
        public void CancelById(int id);
        public void Add(Booking model);
        public List<Booking> GetAllByDate(DateTime startDate, DateTime endDate);
    }
}
