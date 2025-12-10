using DAL.Entities;

namespace DAL.Interfaces
{
    public interface IAccommodationService
    {
        public List<Accommodation> GetAll();
        public Accommodation GetById(int id);
        public void DeleteById(int id);
        public void Add(Accommodation model);
        public List<Accommodation> GetByType(int id);
    }
}
