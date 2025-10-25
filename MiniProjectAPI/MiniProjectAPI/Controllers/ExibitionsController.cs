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
                                          join d in _context.Displays
                                          on ex.Id equals d.ExibitionID
                                          join ap in _context.ArtPieces
                                          on d.ArtPieceID equals ap.Id
                                          orderby ex.StartDateTime
                                          select new
                                          {
                                              Exhibitions = ex,
                                              ArtPieces = ap,
                                          }).DefaultIfEmpty();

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
                        Category = ex.Exhibitions.Category,
                        EndDateTime = ex.Exhibitions.EndDateTime,
                        Id = ex.Exhibitions.Id,
                        Name = ex.Exhibitions.Name,
                        StartDateTime = ex.Exhibitions.StartDateTime,
                    };
                    exibitions.Add(singleExhibition);
                }

                ResponseData.Data = exibitions;
                return new JsonResult(ResponseData.Data)
                {
                    ContentType = "application/json",
                    StatusCode = 200
                };
            }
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

        [HttpGet]
        [Route("{id:int}")]
        public IActionResult GetExibition(int id)
        {
            var exibition = (from ex in _context.Exhibitions
                                 join d in _context.Displays
                                 on ex.Id equals d.ExibitionID
                                 join ap in _context.ArtPieces
                                 on d.ArtPieceID equals ap.Id
                                 where ex.Id == id
                                 select new
                                 {
                                     Exhibitions = ex,
                                     ArtPieces = ap,
                                 }).FirstOrDefault();
            if (exibition == null)
            {
                return new JsonResult("Exibition Not Found")
                {
                    ContentType = "application/json",
                    StatusCode = 404
                };
            }
            else
            {
                var singleExhibition = new ExhibitionData
                {
                    Category = exibition.Exhibitions.Category,
                    EndDateTime = exibition.Exhibitions.EndDateTime,
                    Id = exibition.Exhibitions.Id,
                    Name = exibition.Exhibitions.Name,
                    StartDateTime = exibition.Exhibitions.StartDateTime,
                };
                ResponseData.Data = singleExhibition;
                return new JsonResult(ResponseData.Data)
                {
                    ContentType = "application/json",
                    StatusCode = 200
                };
            }
        }

        private bool ExibitionExists(int id)
        {
            return _context.Exhibitions.Any(e => e.Id == id);
        }
    }
}
