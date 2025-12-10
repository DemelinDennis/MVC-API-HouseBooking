using DAL.Entities;
using DAL.Interfaces;
using DAL.Services;
using HouseBooking.API.Dto;
using HouseBooking.API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HouseBooking.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccommodationTypeController : ControllerBase
    {
        private IAccommodationTypeService _accommodationTypeService;
        private IAccommodationService _accommodationService;
        private IBookingService _bookingService;
        private AccommodationDBContext _context;
        public AccommodationTypeController(IAccommodationTypeService accommodationTypeService, AccommodationDBContext context, IAccommodationService accommodationService, IBookingService bookingService)
        {
            _accommodationTypeService = accommodationTypeService;
            _context = context;
            _accommodationService = accommodationService;
            _bookingService = bookingService;
        }
        [HttpGet]
        public ActionResult<IEnumerable<AccommodationTypeDto>> GetAll()
        {
            return Ok(_accommodationTypeService.GetAll().Select(t => new AccommodationTypeDto { Id = t.Id, Name = t.Name, BasePrice = t.BasePrice, Description = t.Description, MaxCapacity = t.MaxCapacity }).ToList());
        }
        [HttpGet("Seach")]
        public ActionResult<IEnumerable<AccommodationTypeDto>> Search([FromQuery] TypeSearchOptions options)
        {
            IQueryable<AccommodationType> types = _context.AccommodationTypes;
            if (options.MinCapacity != null)
            {
                types = types.Where(c => c.MaxCapacity >= options.MinCapacity);
            }
            if (options.MaxPrice != null)
            {
                types = types.Where(p => p.BasePrice >= options.MaxPrice);
            }
            if(options.ArrivalDate!= null || options.DapartureDate != null)
            {
                List<Accommodation> avAccommodations = AvaibleAccommodations((DateTime)options.ArrivalDate, (DateTime)options.DapartureDate);
                var typeIds = avAccommodations.Select(a => a.AccommodationTypeId).ToList();
                types = types.Where(t => typeIds.Contains(t.Id));
            }

            return types.Select(t => new AccommodationTypeDto { Id = t.Id, Name = t.Name, BasePrice = t.BasePrice, Description = t.Description, MaxCapacity = t.MaxCapacity }).ToList();
        }
        private List<Accommodation> AvaibleAccommodations(DateTime start, DateTime end)
        {
            List<Accommodation> aList = _accommodationService.GetAll();
            List<Booking> bList = _bookingService.GetAllByDate(start, end);

            foreach (var accommodation in aList)
            {
                foreach (var booking in bList)
                {
                    if (booking.AccommodationId == accommodation.Id)
                    {
                        bList.Remove(booking);
                    }
                }            
            }
            return aList;
        }
    }
}
