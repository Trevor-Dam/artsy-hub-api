using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ArtsyHubAPI.Models;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Authorization;
using ArtsyHubAPI.Data;
using ArtsyHubAPI.Responses;
using ArtsyHubAPI.Requests;

namespace ArtsyHubAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("origin")]
    [AllowAnonymous]
    public class ExibitionsController(ProjectDataContext context) : ControllerBase
    {
        private readonly ProjectDataContext _context = context;

        [HttpGet]
        public IActionResult GetExhibitions()
        {
            List<ExhibitionData> exibitions = [];
            dynamic currentExhibitions = (from ex in _context.Exhibitions
                                          orderby ex.StartDateTime
                                          select ex).DefaultIfEmpty();

            if (currentExhibitions == null)
            {
                return new JsonResult("No Exhibitions Found")
                {
                    ContentType = "application/json",
                    StatusCode = 400
                };
            }
            else
            {
                foreach (var ex in currentExhibitions)
                {
                    var singleExhibition = new ExhibitionData
                    {
                        Category = ex.Category,
                        EndDateTime = ex.EndDateTime,
                        Id = ex.Id,
                        Name = ex.Name,
                        StartDateTime = ex.StartDateTime
                    };
                    exibitions.Add(singleExhibition);
                }
                }
                ResponseData.Data = exibitions;
                return new JsonResult(ResponseData.Data)
                {
                    ContentType = "application/json",
                    StatusCode = 200
                };
            }

        [HttpPost]
        public IActionResult CreateExibition([FromBody] ExhibitionSchema exhibition)
        {
            var existingSlot = (from ex in _context.Exhibitions
                                where ex.StartDateTime >= exhibition.StartDateTime
                                && ex.EndDateTime <= exhibition.EndDateTime
                                select ex).FirstOrDefault();

            if (existingSlot != null)
            {
                return new JsonResult("Slot already taken")
                {
                    ContentType = "application/json",
                    StatusCode = 409
                };
            }
            var newExibition = new Exibition
            {
                Name = exhibition.Name,
                StartDateTime = exhibition.StartDateTime,
                EndDateTime = exhibition.EndDateTime,
                AvailableCapacity = exhibition.Capacity,
                Category = exhibition.Category
            };
            _context.Exhibitions.Add(newExibition);
            try
            {
                _context.SaveChanges();
                return new JsonResult(newExibition)
                {
                    ContentType = "application/json",
                    StatusCode = 200
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.GetBaseException().Message);
                return new JsonResult("Could not create exibition")
                {
                    ContentType = "application/json",
                    StatusCode = 400
                };
            }
        }

        private bool ExibitionExists(int id)
        {
            return _context.Exhibitions.Any(e => e.Id == id);
        }
    }
}
