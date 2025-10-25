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
        [Consumes("application/json")]
        public IActionResult CreateBooking([FromBody] BookingSchema bookingDetails)
        {
                var newBooking = new Booking
                {
                    UserId = bookingDetails.UserId,
                    NoOfTickets = bookingDetails.NoOfGuests,
                    ExibitionId = bookingDetails.ExhibitionId,
                    IsConfirmed = false,
                    IsDeleted = false
                };
                _context.Bookings.Add(newBooking);

            try
            {
                _context.SaveChanges();
                return new JsonResult(newBooking)
                {
                    ContentType = "application/json",
                    StatusCode = 201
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
            try { 
            dynamic existingBookings = _context.Bookings
                .Join(_context.Exhibitions,
                      b => b.ExibitionId,
                      e => e.Id,
                      (b, e) => new { Bookings = b, Exhibitions = e })
                .Join(_context.Users,
                      be => be.Bookings.UserId,
                      u => u.Id,
                      (be, u) => new { be.Bookings, be.Exhibitions, Visitors = u })
                .Where(x => x.Visitors.Role.Equals("Visitor"))
                .DefaultIfEmpty();

                if (existingBookings == null)
                {
                    return new JsonResult("No bookings found")
                    {
                        ContentType = "application/json",
                        StatusCode = 400
                    };
                }
                else
                {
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
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.GetBaseException().Message);
                return new JsonResult("Could not retrieve bookings")
                {
                    ContentType = "application/json",
                    StatusCode = 400
                };
            }
            }
        

        [HttpPut]
        [Route("{exhibitionId:int}")]
        public IActionResult ConfirmBooking([FromBody] BookingSchema[] bookings, int exhibitionId)
        {
            List<BookingData> bookingDto = [];
            foreach (BookingSchema booking in bookings)
            {
                if (booking.ExhibitionId != exhibitionId)
                {
                    return new JsonResult("Exhibition ID mismatch")
                    {
                        ContentType = "application/json",
                        StatusCode = 400
                    };
                }
                var existingBookings = _context.Bookings
                .Where(b => b.ExibitionId == exhibitionId && b.UserId == booking.UserId)
                .FirstOrDefault();
                if (existingBookings == null)
                {
                    return new JsonResult("Booking not found")
                    {
                        ContentType = "application/json",
                        StatusCode = 404
                    };
                }
                else
                {
                    existingBookings.IsConfirmed = booking.IsConfirmed;
                    existingBookings.IsDeleted = booking.IsDeleted;
                }
                var singleBookingData = new BookingData
                {
                    Id = existingBookings.Id,
                    UserId = existingBookings.UserId,
                    NumGuests = existingBookings.NoOfTickets,
                };
                bookingDto.Add(singleBookingData);
            }
            try
            {
                _context.SaveChanges();
                return new JsonResult(bookingDto)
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
                    StatusCode = 409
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
            dynamic existingBookings = _context.Bookings
                .Join(_context.Exhibitions,
                      b => b.ExibitionId,
                      e => e.Id,
                      (b, e) => new { Bookings = b, Exhibitions = e })
                .Join(_context.Users,
                      be => be.Bookings.UserId,
                      u => u.Id,
                      (be, u) => new { be.Bookings, be.Exhibitions, Visitors = u })
                .Where(x => x.Visitors.Role.Equals("Visitor"))
                .Where(x => x.Visitors.Id == userId)
                .DefaultIfEmpty();
            try
            {
                bool isNotNull = ((existingBookings.Exhibitions != null) && (existingBookings.Visitors != null) && (existingBookings.Bookings != null));
                if (existingBookings == null)
                {
                    return new JsonResult("No bookings found")
                    {
                        ContentType = "application/json",
                        StatusCode = 403
                    };
                }
                else if (!isNotNull)
                {
                    return new JsonResult("No bookings found")
                    {
                        ContentType = "application/json",
                        StatusCode = 409
                    };
                }
                else
                {
                    foreach (var data in existingBookings)
                    {
                        var singleBookingData = new BookingData
                        {
                            Id = data.Bookings.Id,
                            UserId = data.Bookings.UserId,
                            UserName = data.Visitors.Name,
                            UserSurname = data.Visitors.Surname,
                            UserEmail = data.Visitors.Email,
                            NumGuests = data.Bookings.NumGuests,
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
            catch (Exception ex)
            {
                Console.WriteLine(ex.GetBaseException().Message);
                return new JsonResult("Could not retrieve bookings")
                {
                    ContentType = "application/json",
                    StatusCode = 400
                };
            }
        }

        [HttpGet]
        [Route("Insights")]
        public IActionResult CountAttendance()
        {
            List<BookingAnalysis> bookingAnalyses = [];
            dynamic records = _context.Bookings
                .Join(_context.Guests,
                b => b.Id,
                g => g.BookingId,
                (b, g) => new { Bookings = b, Guests = g })
                .Join(_context.Exhibitions,
                bg => bg.Bookings.ExibitionId,
                e => e.Id,
                (bg, e) => new { TotalBookings = bg, Exhibitions = e })
                .Where(bge => bge.TotalBookings.Guests.HasAttended || bge.TotalBookings.Bookings.IsConfirmed)
                .GroupBy(bge => bge.Exhibitions.StartDateTime)
                .Select(bge => new { ExhibitionDate = bge.Key, TotalAttendance = bge.Count(bg => bg.TotalBookings.Bookings.IsConfirmed
                || bg.TotalBookings.Guests.HasAttended) })
                .DefaultIfEmpty();
            if (records == null)
            {
                return new JsonResult("No attendance Recorded")
                {
                    ContentType = "application/json",
                    StatusCode = 400
                };
            }
            else
            {
                foreach (var record in records)
                {
                    var analysis = new BookingAnalysis
                    {
                        ExhibitionDate = record.ExhibitionDate,
                        TotalAttendance = record.TotalAttendance
                    };
                    bookingAnalyses.Add(analysis);
                }
                return new JsonResult(bookingAnalyses)
                {
                    ContentType = "application/json",
                    StatusCode = 200
                };
            }
        }

        [HttpPut]
        public IActionResult UpdateBooking(BookingSchema[] bookings)
        {
            List<Booking> updatedBookings = [];
            foreach (BookingSchema booking in bookings)
            {
                var currentBooking = _context.Bookings.Find(booking.BookingId);
                if (currentBooking != null) {
                    var updateBooking = new Booking
                    {
                        Id = currentBooking.Id,
                        UserId = currentBooking.UserId,
                        NoOfTickets = currentBooking.NoOfTickets,
                        IsConfirmed = booking.IsConfirmed,
                        IsDeleted = booking.IsDeleted
                    };
                    updatedBookings.Add(updateBooking);
                }
                else
                {
                    throw new ArgumentException("Booking does not exist");
                }
            }
            _context.Bookings.UpdateRange(updatedBookings);
            try
            {
                _context.SaveChanges();
                return new JsonResult(updatedBookings)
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
                    StatusCode = 409
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.GetBaseException().Message);
                return new JsonResult("Could not update booking")
                {
                    ContentType = "application/json",
                    StatusCode = 400
                };
            }
        }
    }
}
    public class BookingAnalysis
{
    public DateTime ExhibitionDate { get; set; }
    public int TotalAttendance { get; set; }
}
    public class BookingSchema
    {
        public int UserId { get; set; }
        public int ExhibitionId { get; set; }
        public bool IsConfirmed { get; set; }
        public bool IsDeleted { get; set; }
        public int? BookingId { get; set; }
        public int NoOfGuests { get; set; }
    }

