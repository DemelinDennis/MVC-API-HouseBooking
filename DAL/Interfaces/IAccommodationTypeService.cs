using DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IAccommodationTypeService
    {
        public List<AccommodationType> GetAll();
        public AccommodationType GetById(int id);
        public void Update(AccommodationType model);
        public void Add(AccommodationType model);
    }
}
