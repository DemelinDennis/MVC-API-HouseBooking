using DAL.Entities;
using DAL.Interfaces;
using DAL.Security;
using HouseBooking.MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Claims;

namespace HouseBooking.MVC.Controllers
{
    //must be logged in
    [Authorize]
    public class BookingController : Controller
    {
        private IBookingService _bookingService;
        private IAccommodationTypeService _typeService;
        private IAccommodationService _accommodationService;
        private readonly UserManager<ApplicationUser> _userMagager;
        private readonly IAuthorizationService AuthorizationService;
        public BookingController(IBookingService bookingService, UserManager<ApplicationUser> userMagager, IAuthorizationService authorizationService, IAccommodationService accommodationService, IAccommodationTypeService typeService)
        {
            _bookingService = bookingService;
            _userMagager = userMagager;
            AuthorizationService = authorizationService;
            _accommodationService = accommodationService;
            _typeService = typeService;
        }
        public async Task<IActionResult> Index()
        {
            IList<BookingViewModel> list = new List<BookingViewModel>();
            if (HttpContext.User.Identity.IsAuthenticated)
            {
                ApplicationUser user = await _userMagager.GetUserAsync(HttpContext.User);
                var claim = await _userMagager.GetClaimsAsync(user);
                if((await AuthorizationService.AuthorizeAsync(User, "AdminOnly")).Succeeded)
                {
                    //Admins list(full)
                    list = _bookingService.GetAll().Where(b => b.ArrivalDate >= DateTime.Now).Select(b => new BookingViewModel { Id = b.Id, AccommodationId = b.AccommodationId, ArrivalDate = b.ArrivalDate, DapartureDate = b.DapartureDate, BookingStatus = b.BookingStatus, TotalPrice = b.TotalPrice, UserId = b.UserId }).ToList();
                }
                else list = _bookingService.GetAll().Where(b => b.ArrivalDate >= DateTime.Now && b.UserId == user.Id).Select(b => new BookingViewModel { Id = b.Id, AccommodationId = b.AccommodationId, ArrivalDate = b.ArrivalDate, DapartureDate = b.DapartureDate, BookingStatus = b.BookingStatus, TotalPrice = b.TotalPrice, UserId = b.UserId }).ToList();
                //User specific list
            }
            return View(list);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Cancel(int id)
        {
            if (id != null)
            {
                Booking booking = _bookingService.GetById(id);
                if(booking.ArrivalDate < DateTime.Now.AddDays(7)) 
                { 
                    //return with error
                    ModelState.AddModelError("", "Boekingen annuleren kan enkel verder dan 7 dagen");
                    return RedirectToAction("Details",id);
                }
                else
                {
                    _bookingService.CancelById(id);
                    return RedirectToAction("Details", id);
                }                
            }
            return RedirectToAction("Index");
        }
        public IActionResult Details(int id)
        {
            BookingViewModel model = new BookingViewModel(_bookingService.GetById(id));
            model.AccommodationType = _accommodationService.GetById(model.AccommodationId).AccommodationType;
            return View(model);
        }
        [HttpGet]
        public IActionResult AddBooking()
        {
            CreateBookingViewModel model = new CreateBookingViewModel();
            model.Types = FillTypesListItems();
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddBooking(CreateBookingViewModel model, int id)
        {
            List<Accommodation> accommodations = AvaibleAccommodations(model.SelectedTypeId, model.ArrivalDate, model.DapartureDate);
            ApplicationUser user = await _userMagager.GetUserAsync(HttpContext.User);
            if (accommodations.Count == 0)
            {
                ModelState.AddModelError("","No houses avaible");
            }
            else if (model.ArrivalDate <= DateTime.Now || model.ArrivalDate >= model.DapartureDate)
            {
				ModelState.AddModelError("", "Incorrect date");
			}
			else
            {
                if (ModelState.IsValid)
                {
                Booking newModel = new Booking { 
                    Id = id,
                    AccommodationId = accommodations.First().Id,
                    ArrivalDate = model.ArrivalDate,
                    DapartureDate = model.DapartureDate,
                    BookingStatus = BookingStatusEnum.BOOKED,
                    TotalPrice = PriceCalc(model.SelectedTypeId, model.ArrivalDate, model.DapartureDate),
                    UserId = user.Id, };
                _bookingService.Add(newModel);
                return RedirectToAction("Index");
                }
            }
            return View(model);
        }
        private List<Accommodation> AvaibleAccommodations(int requestedType, DateTime start, DateTime end)
        {    
            List<Accommodation> aList= _accommodationService.GetByType(requestedType);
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
        private int TotalDaysCalc(DateTime start, DateTime end)
        {
            TimeSpan diff = end.Subtract(start);
            int days = diff.Days;
            return days;
        }
        private double PriceCalc(int type, DateTime start, DateTime end)
        {
            AccommodationType acc = _typeService.GetById(type);
            return acc.BasePrice * TotalDaysCalc(start, end);
        }
        private List<SelectListItem> FillTypesListItems()
        {
            return _typeService.GetAll().Select(x => new SelectListItem(x.Name, x.Id.ToString())).ToList();
        }
    }
}
