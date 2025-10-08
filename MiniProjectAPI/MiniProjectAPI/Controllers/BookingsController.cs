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
using ArtsyHubAPI.Requests;

namespace ArtsyHubAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("origin")]
    [AllowAnonymous]
    public class BookingsController(ProjectDataContext context) : ControllerBase
    {
        private readonly ProjectDataContext _context = context;

        [HttpPost]
        public IActionResult CreateBooking([FromBody] BookingSchema bookingDetails)
        {
            dynamic bookings = (from b in _context.Bookings
                                join e in _context.Exhibitions
                                on b.ExibitionId equals e.Id
                                select new
                                {
                                    Bookings = b,
                                    Exhibitions = e
                                }).DefaultIfEmpty();
            int totalBookings = 0;
            bool isFull = false;
            int totalCapacity = 0;
            Booking newBooking = null;
            if (bookings != null)
            {
                foreach (var booking in bookings)
                {
                    totalBookings += booking.Bookings.NoOfTickets;
                    totalCapacity = booking.Exhibitions.AvailableCapacity;
                }
                int proposedBooking = totalBookings + bookingDetails.NoOfGuests;
                isFull = (proposedBooking > totalCapacity);
                if (isFull)
                {
                    return new JsonResult("Exhibition is now full")
                    {
                        ContentType = "application/json",
                        StatusCode = 400
                    };
                }
                else
                {
                    newBooking = new Booking
                    {
                        UserId = bookingDetails.UserId,
                        NoOfTickets = bookingDetails.NoOfGuests,
                        ExibitionId = bookingDetails.ExhibitionId,
                        IsConfirmed = false,
                        IsDeleted = false
                    };
                }
            }
            else
            {
                newBooking = new Booking
                {
                    UserId = bookingDetails.UserId,
                    NoOfTickets = bookingDetails.NoOfGuests,
                    ExibitionId = bookingDetails.ExhibitionId,
                    IsConfirmed = false,
                    IsDeleted = false
                };
            }

            if (newBooking != null)
            {
                _context.Bookings.Add(newBooking);
            }
            else
            {
                return new JsonResult("Booking is empty")
                {
                    ContentType = "application/json",
                    StatusCode = 409
                };
            }

            try
            {
                _context.SaveChanges();
                return new JsonResult(newBooking)
                {
                    ContentType = "application/json",
                    StatusCode = 200
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.GetBaseException().Message);
                return new JsonResult("Could not create booking")
                {
                    ContentType = "application/json",
                    StatusCode = 400
                };
            }
        }

        [HttpGet]
        public IActionResult GetBookings()
        {
            List<BookingData> bookings = [];
            dynamic existingBookings = (from b in _context.Bookings
                                        join e in _context.Exhibitions
                                        on b.ExibitionId equals e.Id
                                        join u in _context.Users
                                        on b.UserId equals u.Id
                                        where u.Role.Equals("Visitor")
                                        && e.StartDateTime >= DateTime.Today
                                        && e.EndDateTime <= DateTime.Now
                                        select new
                                        {
                                            Bookings = b,
                                            Exhibitions = e,
                                            Visitors = u,
                                        }).DefaultIfEmpty();

            if (existingBookings == null)
            {
                return new JsonResult("No bookings found")
                {
                    ContentType = "application/json",
                    StatusCode = 400
                };
            }
            foreach (var data in existingBookings)
            {
                var exhibitions = new ExhibitionData
                {
                    Id = data.Exhibitions.Id,
                    Name = data.Exhibitions.Name,
                    Category = data.Exhibitions.Category,
                    StartDateTime = data.Exhibitions.StartDateTime,
                    EndDateTime = data.Exhibitions.EndDateTime,
                };
                var singleBookingData = new BookingData
                {
                    Id = data.Bookings.Id,
                    Exhibition = exhibitions,
                    UserId = data.Visitors.Id,
                    UserName = data.Visitors.Name,
                    UserSurname = data.Visitors.Surname,
                    UserEmail = data.Visitors.Email,
                    NumGuests = data.Visitors.NumGuests,
                };
                bookings.Add(singleBookingData);
            }
            return new JsonResult(bookings)
            {
                ContentType = "application/json",
                StatusCode = 200
            };
        }

        [HttpPut]
        [Route("{exhibitionId:int}")]
        public IActionResult ConfirmBooking([FromBody] BookingSchema[] bookings, int exhibitionId)
        {
            List<Booking> bookingList = [];
            var existingBookings = _context.Bookings
                .Where(b => b.ExibitionId == exhibitionId)
                .DefaultIfEmpty();
            if (existingBookings == null)
            {
                return new JsonResult("Booking not found")
                {
                    ContentType = "application/json",
                    StatusCode = 404
                };
            }
            foreach (var booking in bookings)
            {
                var bookingToConfirm = new Booking
                {
                    Id = booking.BookingId,
                    UserId = booking.UserId,
                    NoOfTickets = booking.NoOfGuests,
                    ExibitionId = booking.ExhibitionId,
                    IsConfirmed = booking.IsConfirmed,
                    IsDeleted = booking.IsDeleted
                };
                bookingList.Add(bookingToConfirm);
            }
            
            _context.Bookings.UpdateRange(bookingList);
            try
            {
                _context.SaveChanges();
                return new JsonResult(bookingList)
                {
                    ContentType = "application/json",
                    StatusCode = 200
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.GetBaseException().Message);
                return new JsonResult("Could not confirm booking")
                {
                    ContentType = "application/json",
                    StatusCode = 400
                };
            }
        }

        [HttpGet]
        [Route("user/{userId:int}")]
        public IActionResult GetUserBookings(int userId)
        {
            List<BookingData> bookings = [];
            dynamic existingBookings = (from b in _context.Bookings
                                        join e in _context.Exhibitions
                                        on b.ExibitionId equals e.Id
                                        join u in _context.Users
                                        on b.UserId equals u.Id
                                        where u.Id == userId
                                        && u.Role.Equals("Visitor")
                                        && e.StartDateTime >= DateTime.Today
                                        && e.EndDateTime <= DateTime.Now
                                        select new
                                        {
                                            Bookings = b,
                                            Exhibitions = e,
                                            Visitors = u,
                                        }).DefaultIfEmpty();
            if (existingBookings == null)
            {
                return new JsonResult("No bookings found")
                {
                    ContentType = "application/json",
                    StatusCode = 400
                };
            }
            foreach (var data in existingBookings)
            {
                var exhibitions = new ExhibitionData
                {
                    Id = data.Exhibitions.Id,
                    Name = data.Exhibitions.Name,
                    Category = data.Exhibitions.Category,
                    StartDateTime = data.Exhibitions.StartDateTime,
                    EndDateTime = data.Exhibitions.EndDateTime,
                };
                var singleBookingData = new BookingData
                {
                    //Id = data.Bookings.Id,
                    Exhibition = exhibitions,
                    //UserId = data.Visitors.Id,
                    UserName = data.Visitors.Name,
                    UserSurname = data.Visitors.Surname,
                    UserEmail = data.Visitors.Email,
                    NumGuests = data.Visitors.NumGuests,
                };
                bookings.Add(singleBookingData);
            }
            return new JsonResult(bookings)
            {
                ContentType = "application/json",
                StatusCode = 200
            };
        }
    }

    public class BookingSchema
    {
        public int UserId { get; set; }
        public int ExhibitionId { get; set; }
        public bool IsConfirmed { get; set; }
        public bool IsDeleted { get; set; }
        public int BookingId { get; set; }
        public int NoOfGuests { get; set; }
    }
}
