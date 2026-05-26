using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieLibrary.Models;

namespace MovieLibrary.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiFilmsController : ControllerBase
    {
        private readonly MovieLibraryContext _context;

        public ApiFilmsController(MovieLibraryContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetFilms([FromHeader(Name = "X-Api-Token")] string apiToken)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.ApiToken == apiToken);
            
            if (user == null)
            {
                return Unauthorized(new { message = "Brak dostępu. Błędny token API." });
            }

            var films = await _context.Films.Select(f => new 
            {
                f.Id,
                f.Title,
                f.Year,
                f.Rating
            }).ToListAsync();

            return Ok(films);
        }
        [HttpPost]
        public async Task<IActionResult> CreateFilm([FromHeader(Name = "X-Api-Token")] string apiToken, [FromBody] Film film)
        {
            if (!await _context.Users.AnyAsync(u => u.ApiToken == apiToken)) return Unauthorized();

            _context.Films.Add(film);
            await _context.SaveChangesAsync();
            return Ok(film);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFilm(int id, [FromHeader(Name = "X-Api-Token")] string apiToken, [FromBody] Film film)
        {
            if (!await _context.Users.AnyAsync(u => u.ApiToken == apiToken)) return Unauthorized();
            if (id != film.Id) return BadRequest();

            _context.Entry(film).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFilm(int id, [FromHeader(Name = "X-Api-Token")] string apiToken)
        {
            if (!await _context.Users.AnyAsync(u => u.ApiToken == apiToken)) return Unauthorized();

            var film = await _context.Films.FindAsync(id);
            if (film == null) return NotFound();

            _context.Films.Remove(film);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}