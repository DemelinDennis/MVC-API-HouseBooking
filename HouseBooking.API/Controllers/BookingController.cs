using DAL.Entities;
using DAL.Interfaces;
using DAL.Security;
using HouseBooking.API.Dto;
using Microsoft.AspNet.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;

namespace HouseBooking.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private IBookingService _bookingService;
        private readonly Microsoft.AspNetCore.Identity.UserManager<ApplicationUser> _userManager;
        public BookingController(IBookingService bookingService, Microsoft.AspNetCore.Identity.UserManager<ApplicationUser> userManager)
        {
            _bookingService = bookingService;
            _userManager = userManager;
        }
        [HttpGet]
        public ActionResult<IEnumerable<BookingDto>> GetAll(bool showAll)
        {
            IEnumerable<BookingDto> list =_bookingService.GetAll()
                .Select(b => new BookingDto { Id = b.Id, Accommodation = b.AccommodationId, ArrivalDate = b.ArrivalDate, DapartureDate = b.DapartureDate, IsCancelled = BookingToBool(b.BookingStatus), TotalPrice = b.TotalPrice })
                .ToList();

            if (showAll == false) list = list.Where(t =>t.ArrivalDate >= DateTime.UtcNow).ToList();

            return Ok(list);
        }
        [HttpPut]
        [Route("{id}")]
        [Authorize]
        public async Task<ActionResult> Cancel(int id)
        {            
            if (id != null)
            {
                Booking booking = _bookingService.GetById(id);
                var user = await _userManager.FindByEmailAsync(HttpContext.User.Identity.Name);
                var userId = await _userManager.GetUserIdAsync(user);
                //get claims
                var identity = (ClaimsIdentity)User.Identity;
                IEnumerable<Claim> claims = identity.Claims;
                //If User is admin
                foreach(var claim in claims) 
                { 
                    if(claim.Type == "IsAdmin")
                    {
                        _bookingService.CancelById(id);
                        return Ok();
                    }
                }
                //if booking belongs to user
                if (booking.UserId == userId)
                {
                    _bookingService.CancelById(id);
                    return Ok();
                }
                return BadRequest();
            }
            return NotFound();
        }
        static bool BookingToBool(BookingStatusEnum status)
        {
            switch (status)
            {
                case BookingStatusEnum.CANCELLED: return true;
                case BookingStatusEnum.BOOKED: return false;
            }
            return false;
        }
    }
}

