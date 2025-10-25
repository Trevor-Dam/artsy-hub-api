using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ArtsyHubAPI.Data;
using ArtsyHubAPI.Models;
using System.Threading.Tasks.Dataflow;
using ArtsyHubAPI.Responses;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Authorization;

namespace ArtsyHubAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("origin")]
    [AllowAnonymous]
    public class DisplaysController(ProjectDataContext context) : ControllerBase
    {
        private readonly ProjectDataContext _context = context;
        [HttpPost]
        public IActionResult AddPiecesToExhibition([FromBody] DisplaySchema[] display)
        {
            List<Display> piecesOnDisplay = [];
            foreach (DisplaySchema piece in display)
            {
                var newOnDisplay = new Display
                {
                    ArtPieceID = piece.ArtPieceId,
                    ExibitionID = piece.ExibitionId,
                    Status = piece.Status,
                    IsSetup = piece.IsSetup,
                    IsRemoved = piece.IsRemoved
                };
                piecesOnDisplay.Add(newOnDisplay);
            }

            _context.AddRange(piecesOnDisplay);
            try
            {
                _context.SaveChanges();
                return new JsonResult(piecesOnDisplay)
                {
                    ContentType = "application/json",
                    StatusCode = 200
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.GetBaseException().Message);
                Console.WriteLine(ex.GetBaseException().StackTrace);
                return new JsonResult("Could not save Display Items")
                {
                    ContentType = "application/json",
                    StatusCode = 400
                };
            }
        }

        [HttpGet]
        [Route("{exhibitionId:int}")]
        public IActionResult GetPiecesToDisplay(int exhibitionId)
        {
            List<DisplayData> displayData = [];
            try
            {
                var piecesToDisplay = (from d in _context.Displays
                                       join ap in _context.ArtPieces
                                       on d.ArtPieceID equals ap.Id
                                       join e in _context.Exhibitions
                                       on d.ExibitionID equals e.Id
                                       join a in _context.Artists on
                                       ap.ArtistsId equals a.Id
                                       where e.Id == exhibitionId
                                       select new
                                       {
                                           Displays = d,
                                           ArtPieces = ap,
                                           Exibitions = e,
                                           Artists = a
                                       }).DefaultIfEmpty();
                if (piecesToDisplay == null)
                {
                    return new JsonResult("No Display for this exhibition")
                    {
                        ContentType = "application/json",
                        StatusCode = 409
                    };
                }
                else
                {
                    foreach (var piece in piecesToDisplay)
                    {
                        DisplayData data = new()
                        {
                            ArtistId = piece.Artists.Id,
                            ArtistName = piece.Artists.Name,
                            ArtistSurname = piece.Artists.Surname,
                            ArtPieceId = piece.ArtPieces.Id,
                            ArtPieceCategory = piece.ArtPieces.Type,
                            ArtPieceName = piece.ArtPieces.Name,
                            ExhibitionId = piece.Exibitions.Id,
                            ExhibitionStartTime = piece.Exibitions.StartDateTime,
                            ExhibitionName = piece.Exibitions.Name,
                            ArtUrl = $"https://trevordam-001-site1.ktempurl.com/{piece.ArtPieces.ArtFile}",
                        };
                        displayData.Add(data);
                    }
                }
                
                    return new JsonResult(displayData)
                    {
                        ContentType = "application/json",
                        StatusCode = 200
                    };
                }
            catch (Exception ex)
            {
                Console.WriteLine(ex.GetBaseException().Message);
                Console.WriteLine(ex.GetBaseException().StackTrace);
                return new JsonResult("Could not retrieve Display Items")
                {
                    ContentType = "application/json",
                    StatusCode = 400
                };
            
        }
        }

        [HttpPut]
        public IActionResult UpdateDisplayStatus([FromBody] DisplaySchema[] display)
        {
            List<DisplayData> piecesOnDisplay = [];
            foreach (DisplaySchema piece in display)
            {
                var existingDisplay = _context.Displays
                    .FirstOrDefault(d => d.ArtPieceID == piece.ArtPieceId && d.ExibitionID == piece.ExibitionId);
                if (existingDisplay != null)
                {
                    existingDisplay.Status = piece.Status;
                    existingDisplay.IsSetup = piece.IsSetup;
                    existingDisplay.IsRemoved = piece.IsRemoved;
                    var updatedDisplay = new DisplayData
                    {
                        ArtPieceId = existingDisplay.ArtPieceID,
                        ExhibitionId = existingDisplay.ExibitionID,
                        Status = existingDisplay.Status,
                        IsSetup = existingDisplay.IsSetup,
                        IsRemoved = existingDisplay.IsRemoved
                    };
                    piecesOnDisplay.Add(updatedDisplay);
                }
                else {                     
                    return new JsonResult("Display item not found")
                    {
                        ContentType = "application/json",
                        StatusCode = 404
                    };
                }
            }
            try { 
                _context.SaveChanges();
                return new JsonResult(piecesOnDisplay)
                {
                    ContentType = "application/json",
                    StatusCode = 200
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.GetBaseException().Message);
                Console.WriteLine(ex.GetBaseException().StackTrace);
                return new JsonResult("Could not update Display Items")
                {
                    ContentType = "application/json",
                    StatusCode = 400
                };
            }
        }
    }

    public class DisplaySchema
    {
        public int ArtPieceId { get; set; }
        public int ExibitionId { get; set; }
        public string Status { get; set; }
        public bool IsSetup { get; set; }
        public bool IsRemoved { get; set; }
    }
}
