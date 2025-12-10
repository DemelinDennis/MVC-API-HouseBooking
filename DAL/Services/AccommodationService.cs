using DAL.Entities;
using DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DAL.Services
{
    public class AccommodationService : IAccommodationService
    {
        private AccommodationDBContext _context;
        public AccommodationService(AccommodationDBContext context)
        {
            _context = context;
        }

        public void Add(Accommodation model)
        {
            _context.Add<Accommodation>(model);
            _context.SaveChanges();
        }

        public void DeleteById(int id)
        {
            Accommodation toRemove = _context.Find<Accommodation>(id);
            _context.Remove<Accommodation>(toRemove);
            _context.SaveChanges();
        }
        public List<Accommodation> GetAll()
        {
            return _context.Accommodations.Include(l => l.AccommodationType).ToList();
        }

        public Accommodation GetById(int id)
        {
            Accommodation accommodation = _context.Accommodations.Include(i => i.AccommodationType).FirstOrDefault(x => x.Id == id); ;
            return accommodation;
        }
        public List<Accommodation> GetByType(int id)
        {
            return _context.Accommodations.Include(l => l.AccommodationType).Where(a=>a.AccommodationTypeId == id).ToList();
        }
    }
}
