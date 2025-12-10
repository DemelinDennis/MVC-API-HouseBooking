using DAL.Entities;
using DAL.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace DAL.Services
{
    public class AccommodationTypeService : IAccommodationTypeService
    {
        private AccommodationDBContext _context;
        public AccommodationTypeService(AccommodationDBContext context)
        {
            _context = context;
        }
        public void Add(AccommodationType model)
        {
            _context.Add<AccommodationType>(model);
            _context.SaveChanges();
        }

        public List<AccommodationType> GetAll()
        {
            return _context.AccommodationTypes.ToList();
        }

        public AccommodationType GetById(int id)
        {
            AccommodationType accommodationType = _context.Find<AccommodationType>(id);
            return accommodationType;
        }

        public void Update(AccommodationType model)
        {
            _context.AccommodationTypes.Update(model);
            _context.SaveChanges();
        }
    }
}
