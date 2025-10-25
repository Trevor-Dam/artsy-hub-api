using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ArtsyHubAPI.Data;
using ArtsyHubAPI.Models;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Authorization;
using ArtsyHubAPI.Responses;

namespace ArtsyHubAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("origin")]
    [AllowAnonymous]
    public class GuestsController(ProjectDataContext context) : ControllerBase
    {
        private readonly ProjectDataContext _context = context;

        [HttpPost]
        [Consumes("application/json")]
        public IActionResult AddGuest([FromBody] GuestSchema[] guests)
        {
            List<Guest> guestList = [];
            if (guests.Length <= 0)
            {
                return new JsonResult("Guest not included")
                {
                    ContentType = "application/json",
                    StatusCode = 400
                };
            }

            for (int i = 0; i < guests.Length; i++)
            {
                var newGuest = new Guest()
                {
                    Name = guests[i].Name,
                    Surname = guests[i].Surname,
                    Email = guests[i].Email,
                    UserId = guests[i].UserId,
                    BookingId = guests[i].BookingId,
                    HasAttended = false
                };
                guestList.Add(newGuest);
            }
            _context.AddRange(guestList);
            try
            {
                _context.SaveChanges();
                return new JsonResult(guestList)
                {
                    ContentType = "application/json",
                    StatusCode = 200
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.GetBaseException().Message);
                return new JsonResult("Could not add guest")
                {
                    ContentType = "application/json",
                    StatusCode = 403
                };
            }
        }
        [HttpGet]
        [Route("{exhibitionId:int}")]
        public IActionResult GetGuestsAddedToBooking(int exhibitionId)
        {
            List<GuestData> guestList = [];
            dynamic guests = (from g in _context.Guests
                              join b in _context.Bookings
                              on g.BookingId equals b.Id
                              select g).DefaultIfEmpty();
            if (guests == null)
            {
                return new JsonResult("No guest linked to this booking")
                {
                    ContentType = "application/json",
                    StatusCode = 400
                };
            }
            foreach (var guest in guests)
            {
                var singleGuest = new GuestData
                {
                    GuestId = guest.Id,
                    GuestName = guest.Name,
                    GuestSurname = guest.Surname,
                    GuestEmail = guest.Email,
                };
                guestList.Add(singleGuest);
            }
            return new JsonResult(guestList)
            {
                ContentType = "application/json",
                StatusCode = 200
            };
        }

        [HttpPut]
        [Consumes("application/json")]
        public IActionResult UpdateGuestAttendance([FromBody] GuestSchema[] guests)
        {
            List<Guest> guestList = [];
            foreach (GuestSchema guest in guests)
            {
                var existingGuest = _context.Guests.Find(guest.Id);
                if (existingGuest != null)
                {
                    existingGuest.HasAttended = guest.HasAttended;
                }
                else
                {
                    throw new ArgumentException("Could not update guest attendance");
                }
            }
            try
            {
                _context.SaveChanges();
                return new JsonResult(guestList)
                {
                    ContentType = "application/json",
                    StatusCode = 200
                };
            }
            catch (ArgumentException ex)
            {
                return new JsonResult(ex.Message)
                {
                    ContentType = "application/json",
                    StatusCode = 400
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.GetBaseException().Message);
                return new JsonResult("Could not update guest attendance")
                {
                    ContentType = "application/json",
                    StatusCode = 403
                };
            }
        }
    }

    public class GuestSchema
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
        public int UserId { get; set; }
        public int BookingId { get; set; }
        public bool HasAttended { get; set; } = false;
        }
}
