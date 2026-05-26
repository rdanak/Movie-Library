using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieLibrary.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using System.Text.Json;
using System.Linq;


namespace MovieLibrary.Controllers
{
    public class FilmsController : Controller
    {
        private readonly MovieLibraryContext _context;
        private readonly IConfiguration _configuration;

        public FilmsController(MovieLibraryContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<IActionResult> Index(string sortOrder)
        {
            ViewData["YearSort"] = sortOrder == "year_asc" ? "year_desc" : "year_asc";
            ViewData["RatingSort"] = sortOrder == "rating_asc" ? "rating_desc" : "rating_asc";

            var films = _context.Films.AsQueryable();

            films = sortOrder switch
            {
                "year_asc" => films.OrderBy(f => f.Year),
                "year_desc" => films.OrderByDescending(f => f.Year),
                "rating_asc" => films.OrderBy(f => f.Rating),
                "rating_desc" => films.OrderByDescending(f => f.Rating),
                _ => films 
            };

            return View(await films.ToListAsync());
        }

        [Authorize(Policy = "AdminOnly")]
        public IActionResult Create()
        {
            ViewBag.Genres = new SelectList(_context.Genres, "Id", "Name");
            return View();
        }

        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Create(Film film, string submitType)
        {
            if (submitType == "omdb")
            {
                    using var client = new HttpClient();
                    string apiKey = _configuration["OMDb:ApiKey"]; 
                    
                    var response = await client.GetStringAsync($"http://www.omdbapi.com/?t={film.Title}&apikey={apiKey}");
                    var json = JsonDocument.Parse(response).RootElement;

                    if (json.GetProperty("Response").GetString() == "True")
                    {
                        string yearStr = json.GetProperty("Year").GetString()[..4];
                        film.Year = int.Parse(yearStr);

                        string ratingStr = json.GetProperty("imdbRating").GetString();
                        if (double.TryParse(ratingStr, System.Globalization.CultureInfo.InvariantCulture, out double rating))
                        {
                            film.Rating = rating;
                        }
                    }
            }

            _context.Films.Add(film);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> SearchOMDb(string query)
        {
            if (string.IsNullOrEmpty(query) || query.Length < 3) 
                return Json(new List<string>());

            using var client = new HttpClient();
            string apiKey = "22fd73e2";
            
            var response = await client.GetStringAsync($"http://www.omdbapi.com/?s={query}&apikey={apiKey}");
            var json = JsonDocument.Parse(response).RootElement;

            if (json.GetProperty("Response").GetString() == "True")
            {
                var titles = json.GetProperty("Search").EnumerateArray()
                    .Select(m => m.GetProperty("Title").GetString())
                    .Take(5);
                    
                return Json(titles);
            }
            return Json(new List<string>());
        }

        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Delete(int id)
        {
            var film = await _context.Films.FindAsync(id);
            if (film != null)
            {
                _context.Films.Remove(film);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}