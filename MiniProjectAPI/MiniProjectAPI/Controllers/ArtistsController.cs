using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ArtsyHubAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using ArtsyHubAPI.Requests;
using ArtsyHubAPI.Data;
using ArtsyHubAPI.Responses;
using ArtsyHubAPI.Responses.Admin;

namespace ArtsyHubAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("origin")]
    [AllowAnonymous]
    public class ArtistsController(ProjectDataContext context) : ControllerBase
    {
        private readonly ProjectDataContext _context = context;



        [HttpPost]
        [Consumes("application/json")]
        public IActionResult AddArtist([FromBody] ArtistSchema artist)
        {
            var existingArtist = (from a in _context.Artists
                                  where (a.Name == artist.Name)
                                  && (a.Surname == artist.Surname)
                                  select a).FirstOrDefault();
            if (existingArtist != null)
            {
                return new JsonResult("Artist Already Exists")
                {
                    ContentType = "application/json",
                    StatusCode = 409
                };
            }
            /*else if (!AuthoriseByRole())
            {
                return new JsonResult("User not Authorized")
                {
                    ContentType = "application/json",
                    StatusCode = 403
                };
            }*/
            else
            {
                char shortenedRace = StrToCharRace(artist.Race);
                char shortenedGender = StrToCharGender(artist.Gender);

                var newArtist = new Artist
                {
                    Name = artist.Name,
                    Surname = artist.Surname,
                    Bio = artist.Bio,
                    Age = artist.Age,
                    Race = shortenedRace,
                    Gender = shortenedGender,
                    Style = artist.Style
                };
                _context.Add(newArtist);
                try
                {
                    _context.SaveChanges();
                    ResponseData.Data = newArtist;
                    return new JsonResult(ResponseData.Data)
                    {
                        ContentType = "application/json",
                        StatusCode = 201,
                    };
                }
                catch (Exception ex)
                {
                    ex.GetBaseException();
                    Console.WriteLine(ex.GetBaseException().Source);
                    return new JsonResult("Could not Save User")
                    {
                        ContentType = "application/json",
                        StatusCode = 400
                    };
                }
            }
        }

        [HttpPut]
        [Consumes("application/json")]
        public IActionResult UpdateArtist([FromBody] ArtistSchema artist)
        {
            var existingArtist = (from a in _context.Artists
                                  where (a.Name == artist.Name)
                                  && (a.Surname == artist.Surname)
                                  select a).FirstOrDefault();
            if (existingArtist == null)
            {
                return new JsonResult("Artist does not Exists")
                {
                    ContentType = "application/json",
                    StatusCode = 409
                };
            }

            else
            {
                char shortenedRace = StrToCharRace(artist.Race);
                char shortenedGender = StrToCharGender(artist.Gender);

                var artists = new Artist
                {
                    Name = artist.Name,
                    Surname = artist.Surname,
                    Bio = artist.Bio,
                    Age = artist.Age,
                    Race = shortenedRace,
                    Gender = shortenedGender,
                    Style = artist.Style
                };
                _context.Update(artists);
                try
                {
                    _context.SaveChanges();
                    ResponseData.Data = artists;
                    return new JsonResult(ResponseData.Data)
                    {
                        ContentType = "application/json",
                        StatusCode = 201,
                    };
                }
                catch (Exception ex)
                {
                    ex.GetBaseException();
                    Console.WriteLine(ex.GetBaseException().Source);
                    return new JsonResult("Could not Save User")
                    {
                        ContentType = "application/json",
                        StatusCode = 400
                    };
                }
            }
        }

        [HttpDelete]
        [Consumes("application/json")]
        public IActionResult DeleteArtist([FromBody] ArtistSchema artist)
        {
            var existingArtist = (from a in _context.Artists
                                  where (a.Name == artist.Name)
                                  && (a.Surname == artist.Surname)
                                  select a).FirstOrDefault();
            if (existingArtist == null)
            {
                return new JsonResult("Artist Already Exists")
                {
                    ContentType = "application/json",
                    StatusCode = 409
                };
            }

            else
            {
                char shortenedRace = StrToCharRace(artist.Race);
                char shortenedGender = StrToCharGender(artist.Gender);


                var oldArtist = new Artist
                {
                    Name = artist.Name,
                    Surname = artist.Surname,
                    Bio = artist.Bio,
                    Age = artist.Age,
                    Race = shortenedRace,
                    Gender = shortenedGender,
                    Style = artist.Style
                };
                _context.Remove(oldArtist);
                try
                {
                    _context.SaveChanges();
                    ResponseData.Data = oldArtist;
                    return new JsonResult(ResponseData.Data)
                    {
                        ContentType = "application/json",
                        StatusCode = 201,
                    };
                }
                catch (Exception ex)
                {
                    ex.GetBaseException();
                    Console.WriteLine(ex.GetBaseException().Source);
                    return new JsonResult("Could not Save User")
                    {
                        ContentType = "application/json",
                        StatusCode = 400
                    };
                }
            }
        }

        [HttpGet]
        public IActionResult GetArtists()
        {
            List<ArtistData> allArtists = [];

            dynamic artists = (from a in _context.Artists
                               select a).DefaultIfEmpty();
            if (artists == null)
            {
                return new JsonResult("Could not Find any artists")
                {
                    ContentType = "application/json",
                    StatusCode = 400
                };
            }
            else
            {
                foreach (var artist in artists)
                {
                    var artistData = new ArtistData
                    {
                        Id = artist.Id,
                        Name = artist.Name,
                        Surname = artist.Surname,
                        Age = artist.Age,
                        Bio = artist.Bio,
                        Style = artist.Style,
                        Race = CharToStrRace(artist.Race),
                        Gender = CharToStrGender(artist.Gender),
                    };
                    allArtists.Add(artistData);
                }
                ResponseData.Data = allArtists;
                return new JsonResult(ResponseData.Data)
                {
                    ContentType = "application/json",
                    StatusCode = 200
                };
            }
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult GetArtistById(int id)
        {
            var findArtist = (from a in _context.Artists
                              where a.Id == id
                              select a).FirstOrDefault();

            if (findArtist == null)
            {
                return new JsonResult("Artist not Found")
                {
                    ContentType = "application/json",
                    StatusCode = 400
                };
            }
            else
            {
                ResponseData.Data = new ArtistData
                {
                    Id = findArtist.Id,
                    Name = findArtist.Name,
                    Surname = findArtist.Surname,
                    Style = findArtist.Style,
                    Bio = findArtist.Bio,
                    Age = findArtist.Age,
                    Race = CharToStrRace(findArtist.Race),
                    Gender = CharToStrGender(findArtist.Gender)
                };
                return new JsonResult(ResponseData.Data)
                {
                    ContentType = "application/json",
                    StatusCode = 200
                };
            }
        }
        //Utility method converting artist's racial value from the client from string to character before being saved to the database
        private char StrToCharRace(string value)
        {
            switch (value)
            {
                case "African":
                    {
                        return 'B';
                    }
                case "Coloured":
                    {
                        return 'C';
                    }
                case "Indian":
                    {
                        return 'I';
                    }
                case "White":
                    {
                        return 'W';
                    }
                case "Asian":
                    {
                        return 'A';
                    }
                default:
                    {
                        return 'O';
                    }
            }
        }
        //Utility method converting artist's gender value from the client from string to character before being saved to the database
        private char StrToCharGender(string value)
        {
            switch (value)
            {
                case "Male":
                    {
                        return 'M';
                    }
                case "Female":
                    {
                        return 'F';
                    }
                case "Non-Binary":
                    {
                        return 'N';
                    }
                default:
                    {
                        return 'O';
                    }
            }
        }

        private string CharToStrRace(char value)
        {
            switch (value)
            {
                case 'A':
                    {
                        return "Asian";
                    }
                case 'B':
                    {
                        return "African";
                    }
                case 'C':
                    {
                        return "Coloured";
                    }
                case 'I':
                    {
                        return "Indian";
                    }
                case 'W':
                    {
                        return "White";
                    }
                default:
                    {
                        return "Other";
                    }
            }
        }

        private string CharToStrGender(char value)
        {
            switch (value)
            {
                case 'M':
                    {
                        return "Male";
                    }
                case 'F':
                    {
                        return "Female";
                    }
                case 'N':
                    {
                        return "Non-Binary";
                    }
                default:
                    {
                        return "Other";
                    }
            }
        }
    }
}



