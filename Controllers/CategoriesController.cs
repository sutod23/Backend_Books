using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SutoD_BooksWebApi.Models;

namespace SutoD_BooksWebApi.Controllers
{
    // alap útvonal:
    // api/categories
    [Route("api/[controller]")]

    // API controllerként működik
    [ApiController]
    public class CategoriesController : Controller
    {
        // adatbázis kapcsolat
        private readonly LibrarydbContext _context;

        // konstruktor
        // az ASP.NET automatikusan beadja a LibrarydbContextet
        public CategoriesController(LibrarydbContext context)
        {
            _context = context;
        }

        // GET kérés
        // teljes útvonal:
        // api/categories/feladat11
        [HttpGet("feladat11")]
        public async Task<ActionResult<IEnumerable<Category>>> Feladat11()
        {
            try
            {
                // lekérjük az összes kategóriát
                // Include(c => c.Books)
                // azt jelenti: a kategóriákhoz tartozó könyveket is töltse be
                var categories = await _context.Categories
                    .Include(c => c.Books)
                    .ToListAsync();

                // 200 OK válasz JSON-ként
                return Ok(categories);
            }
            catch (Exception ex)
            {
                // ha adatbázis vagy lekérdezési hiba van,
                // akkor 400 Bad Request választ adunk vissza
                return BadRequest(ex.Message);
            }
        }
    }
}