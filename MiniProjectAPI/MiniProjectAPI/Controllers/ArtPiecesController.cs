using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ArtsyHubAPI.Models;
using ArtsyHubAPI.Utils;
using Org.BouncyCastle.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using System.Security.Claims;
using ArtsyHubAPI.Requests;
using ArtsyHubAPI.Data;
using ArtsyHubAPI.Responses;
using Microsoft.Extensions.Options;
using FluentFTP;
using HttpMultipartParser;
using FluentFTP.Exceptions;

namespace ArtsyHubAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("origin")]
    [AllowAnonymous]
    public class ArtPiecesController(ProjectDataContext context, IOptions<FtpSettings> ftpSettings) : ControllerBase
    {
        private readonly ProjectDataContext _context = context;
        private readonly FtpSettings _ftpSettings = ftpSettings.Value;

        [HttpPost]
        [IgnoreAntiforgeryToken]
        [Consumes("multipart/form-data")]
        public IActionResult AddArtPiece()
        {
            ArtPieceSchema artPieceData;
            var formData = HttpContext.Request.ReadFormAsync().Result;
            
            if (formData == null)
            {
                return new JsonResult("Could not read form data")
                {
                    ContentType = "application/json",
                    StatusCode = 404
                };
            }
            else
            {
                bool availability;
                if (formData["isAvailable"] == "on")
                {
                    availability = true;
                }
                else
                {
                    availability = false;
                }
                artPieceData = new()
                {
                    Name = formData["name"]!,
                    Description = formData["description"]!,
                    Type = formData["type"]!,
                    Artist = int.Parse(formData["artist"]!),
                    Value = decimal.Parse(formData["value"]!),
                    IsAvailable = availability,
                    Artifact = formData.Files[0]
                };
            }
            var config = new FtpConfig
            { EncryptAuthenticationOnly = true,
                EncryptionMode = FtpEncryptionMode.None,
                UploadDataType = FtpDataType.Binary,
                LogToConsole = true,
                SslSessionLength = ((1024 ^ 2) * 10),
            };

            var client = new FtpClient(_ftpSettings.Host, _ftpSettings.Username, _ftpSettings.Password, _ftpSettings.Port, config);

            var connectedArtist = FindArtistLinkedToPiece(artPieceData.Artist);

            if (artPieceData.Artifact.Length == 0 || artPieceData.Artifact == null)
            {
                return new JsonResult("File not Uploaded")
                {
                    ContentType = "application/json",
                    StatusCode = 415
                };
            }

            else


                try
                {
                    client.Connect();
                    string combinedName = artPieceData.Name.Replace(" ", "-");
                    string fileName = combinedName;
                    switch (artPieceData.Artifact.ContentType)
                    {
                        case "image/jpeg":
                            {
                                fileName += ".jpeg";
                                break;
                            }
                        case "image/png":
                            {
                                fileName += ".png";
                                break;
                            }
                        default:
                            {
                                return new JsonResult("Incorrect File Type")
                                {
                                    ContentType = "application/json",
                                    StatusCode = 401
                                };
                            }
                    }
                    var filePath = $"images/{fileName}";
                    var remotePath = $"/artsyhub/{filePath}";
                    var isUploaded = client.UploadStream(artPieceData.Artifact.OpenReadStream(), remotePath, FtpRemoteExists.Overwrite, true);
                    if (isUploaded == FtpStatus.Success)
                    {
                        var newArtPiece = new ArtPiece
                        {
                            ArtFile = filePath,
                            ArtistsId = artPieceData.Artist,
                            Name = artPieceData.Name,
                            Description = artPieceData.Description,
                            Type = artPieceData.Type,
                            Value = artPieceData.Value,
                            IsAvailable = artPieceData.IsAvailable
                        };
                        client.Disconnect();
                        _context.Add(newArtPiece);

                        _context.SaveChanges();
                        ResponseData.Data = new ArtPieceResponse
                        {
                            ArtistId = newArtPiece.ArtistsId,
                            Name = newArtPiece.Name,
                            ArtistName = connectedArtist.Name,
                            ArtistSurname = connectedArtist.Surname,
                            Type = newArtPiece.Type,
                            Description = newArtPiece.Description,
                            Id = newArtPiece.Id,
                            ArtUrl = GetArtImageUrl(newArtPiece.ArtFile),
                            Value = newArtPiece.Value.ToString("## ### ###.##"),
                        };
                        return new JsonResult(ResponseData.Data)
                        {
                            ContentType = "application/json",
                            StatusCode = 201
                        };

                    }
                    else
                    {
                        client.Disconnect();
                        return new JsonResult("Could not upload file")
                        {
                            ContentType = "application/json",
                            StatusCode = 400
                        };
                    }
                }
                catch (FtpAuthenticationException ex)
                {
                    Console.WriteLine(ex.Message);
                    Console.WriteLine(ex.StackTrace);
                    return new JsonResult("FTP Error")
                    {
                        ContentType = "application/json",
                        StatusCode = 409
                    };
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.GetBaseException().Message);
                    Console.WriteLine(ex.StackTrace);
                    return new JsonResult("Could not upload file")
                    {
                        ContentType = "application/json",
                        StatusCode = 403
                    };
                }

        }
    
        [HttpGet]
        public IActionResult GetArtPieces()
        {
            dynamic artPieces = (from a in _context.ArtPieces
                                 join ar in _context.Artists
                                 on a.ArtistsId equals ar.Id
                                 where a.IsAvailable == true
                                 select new
                                 {
                                     ArtPieces = a,
                                     ArtistName = ar.Name,
                                     ArtistSurname = ar.Surname,
                                 }).DefaultIfEmpty();
            List<ArtPieceResponse> artPiecesList = [];

            if (artPieces == null)
            {
                return new JsonResult("No Art Pieces Exists")
                {
                    ContentType = "application/json",
                    StatusCode = 400
                };
            }
            else
            {
                foreach(var artPiece in artPieces)
                {
                    //var connectedArtist = await FindArtistLinkedToPiece(artPiece.ArtistsId);
                    artPiecesList.Add(new ArtPieceResponse
                    {
                        ArtistId = artPiece.ArtPieces.ArtistsId,
                        Name = artPiece.ArtPieces.Name,
                        ArtistName = artPiece.ArtistName,
                        ArtistSurname = artPiece.ArtistSurname,
                        Type = artPiece.ArtPieces.Type,
                        Description = artPiece.ArtPieces.Description,
                        Id = artPiece.ArtPieces.Id,
                        ArtUrl = GetArtImageUrl(artPiece.ArtPieces.ArtFile),
                        Value = artPiece.ArtPieces.Value.ToString("## ### ###.##"),
                    });
                }
                ResponseData.Data = artPiecesList;
                return new JsonResult(ResponseData.Data)
                {
                    ContentType = "application/json",
                    StatusCode = 200
                };
            }
        }
        [HttpGet]
        [Route("{artistId}")]
        public IActionResult GetArtPieceByArtist(int artistId)
        {
            List<ArtPieceResponse> artPiecesByArtist = [];
            dynamic artistsArtPieces = (from a in _context.ArtPieces
                                        join ar in _context.Artists
                                        on a.ArtistsId equals ar.Id
                                        where  a.IsAvailable == true
                                              select new
                                              {
                                                  ArtPieces = a,
                                                  ArtistId = artistId,
                                                  ArtistName = ar.Name,
                                                  ArtistSurname = ar.Surname,
                                              }).DefaultIfEmpty();
            //var connectedArtist = await FindArtistLinkedToPiece(artistId);
            if (artistsArtPieces == null)
            {
                return new JsonResult("This artist does not have any art pieces")
                {
                    ContentType = "application/json",
                    StatusCode = 400
                };
            }
            else
            {
                List<ArtPieceResponse> artPieces = [];
                foreach (var artPiece in artistsArtPieces)
                {
                    
                    artPiecesByArtist.Add(new ArtPieceResponse
                    {
                        ArtistId = artPiece.ArtPieces.ArtistsId,
                        Name = artPiece.ArtPieces.Name,
                        ArtistName = artPiece.ArtistName,
                        ArtistSurname = artPiece.ArtistSurname,
                        Type = artPiece.ArtPieces.Type,
                        Description = artPiece.ArtPieces.Description,
                        Id = artPiece.ArtPieces.Id,
                        ArtUrl = GetArtImageUrl(artPiece.ArtPieces.ArtFile),
                        Value = artPiece.ArtPieces.Value.ToString("## ### ###.##"),

                    });
                }
                ResponseData.Data = artPieces;
                return new JsonResult(ResponseData.Data)
                {
                    ContentType = "application/json",
                    StatusCode = 200
                };
            }
        }
        [HttpPut]
        public IActionResult UpdateArtPiece([FromBody] ArtPieceSchema artPieceSchema, [FromRoute] int id)
        {
            var artPiece = ArtPieceExists(id);
            if (artPiece == null)
            {
                return new JsonResult("Could not find art piece")
                {
                    ContentType = "application/json",
                    StatusCode = 409
                };
            }
            else
            {
                var putArtpiece = new ArtPiece
                {
                    Name = artPieceSchema.Name,
                    Description = artPieceSchema.Description,
                    Value = artPieceSchema.Value,
                    ArtFile = artPiece.ArtFile,
                    ArtistsId = artPiece.ArtistsId,
                    Id = artPiece.Id,
                };
                _context.Update(putArtpiece);
                
                try
                {
                    _context.SaveChangesAsync();
                    return new JsonResult(putArtpiece)
                    {
                        ContentType = "application/json",
                        StatusCode = 200
                    };
                }
                catch (Exception ex)
                {
                    ex.GetBaseException();
                    Console.WriteLine(ex.GetBaseException().StackTrace);
                    return new JsonResult("Could not update art piece")
                    {
                        ContentType = "application/json",
                        StatusCode = 400
                    };
                }
            }
        }

        [HttpGet]
        public IActionResult GetArtPieceByType([FromQuery] string? category)
        {
            dynamic pieces;
            List<ArtPieceResponse> artPieceData = [];
            if (category == null)
            {
                pieces = (from ap in _context.ArtPieces
                          join a in _context.Artists
                          on ap.ArtistsId equals a.Id
                          select new
                          {
                              ArtPieces = ap,
                              ArtistName = a.Name,
                              ArtistSurname = a.Surname,
                          }).DefaultIfEmpty();
            }
            else
            {
                pieces = (from ap in _context.ArtPieces
                          join a in _context.Artists
                          on ap.ArtistsId equals a.Id
                          where ap.Type == category
                          select new
                          {
                              ArtPieces = ap,
                              ArtistName = a.Name,
                              ArtistSurname = a.Surname,
                          }).DefaultIfEmpty();
            }

            if (pieces == null)
            {
                return new JsonResult("Could not find Art Pieces")
                {
                    ContentType = "application/json",
                    StatusCode = 409
                };
            }
            foreach (var artPiece in pieces)
            {
                var singleData = new ArtPieceResponse
                {
                    ArtistId = artPiece.ArtPieces.ArtistsId,
                    Name = artPiece.ArtPieces.Name,
                    ArtistName = artPiece.ArtistName,
                    ArtistSurname = artPiece.ArtistSurname,
                    Type = artPiece.ArtPieces.Type,
                    Description = artPiece.ArtPieces.Description,
                    Id = artPiece.ArtPieces.Id,
                    ArtUrl = GetArtImageUrl(artPiece.ArtPieces.ArtFile),
                    Value = artPiece.ArtPieces.Value.ToString("## ### ###.##"),
                };
                artPieceData.Add(singleData);
            }
            return new JsonResult(artPieceData)
            {
                ContentType = "application/json",
                StatusCode = 200
            };
        }
        private ArtPiece ArtPieceExists(int id)
        {
            var existingArtPiece = (from a in _context.ArtPieces
                                    where a.Id == id
                                    select a).FirstOrDefault();
            if (existingArtPiece == null)
            {
                return null;
            }
            else
            {
                return existingArtPiece;
            }
        }

        private static string GetArtImageUrl(string fileName)
        {
            return $"https://trevordam-001-site1.ktempurl.com/{fileName}";
        }

        private bool UserIsAdmin()
        {
            var role = this.User.FindFirstValue(ClaimTypes.Role);
            return ((role == "Admin") || (role == "Owner"));
        }

        private Artist FindArtistLinkedToPiece(int id)
        {

            return _context.Artists.First(x => x.Id == id);
        }
    }
}



public class ArtPieceResponse
{
    public int Id { get; set; }
    public string Name { set; get; }
    public string Description { set; get; }
    public string Type { set; get; }
    public int ArtistId { get; set; }
    public string ArtistName { set; get; }
    public string ArtistSurname { set; get; }
    public string ArtUrl { set; get; }
    public bool IsAvailable { get; set; }
    public string Value { get; set; }
}
