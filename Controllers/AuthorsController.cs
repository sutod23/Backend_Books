using Microsoft.AspNetCore.Mvc; // API controller dolgok
using Microsoft.EntityFrameworkCore; // Include, CountAsync, FirstOrDefaultAsync stb.
using SutoD_BooksWebApi.Models; // Models mappa osztályai

namespace SutoD_BooksWebApi.Controllers
{
    // Az URL alapja:
    // api/authors
    [Route("api/[controller]")]

    // API controllerként működik
    [ApiController]

    // AuthorsController osztály
    public class AuthorsController : ControllerBase
    {
        // Adatbázis kapcsolat változó
        private readonly LibrarydbContext _context;

        // Konstruktor
        // Az ASP.NET automatikusan beadja az adatbázis kapcsolatot
        public AuthorsController(LibrarydbContext context)
        {
            // eltároljuk a contextet
            _context = context;
        }

        // GET kérés kezelése
        // URL:
        // api/authors/feladat9/Linda Wilson
        [HttpGet("feladat9/{authorName}")]

        // Egy Author objektumot adunk vissza
        public async Task<ActionResult<Author>> Feladat9(string authorName)
        {
            // Lekérjük azt a szerzőt,
            // akinek a neve megegyezik az URL-ben kapott névvel

            // Include(a => a.Books)
            // = a szerző könyveit is kérje le

            // FirstOrDefaultAsync
            // = az első megfelelő rekordot adja vissza
            // ha nincs ilyen, akkor null

            var author = await _context.Authors
                .Include(a => a.Books)
                .FirstOrDefaultAsync(a => a.AuthorName == authorName);

            // Ha nincs ilyen szerző
            if (author == null)
            {
                // 404 Not Found válasz
                return NotFound();
            }

            // 200 OK válasz
            // benne a szerző adataival és könyveivel
            return Ok(author);
        }

        // GET kérés
        // URL:
        // api/authors/feladat12
        [HttpGet("feladat12")]

        // Darabszámot adunk vissza
        public async Task<ActionResult> Feladat12()
        {
            try
            {
                // Megszámolja az Authors tábla rekordjait
                int darab = await _context.Authors.CountAsync();

                // 200 OK válasz
                // visszaadja a szerzők számát
                return Ok($"Szerzők száma: {darab}");
            }
            catch (Exception ex)
            {
                // Ha adatbázis hiba történik

                // 400-as hibakódot küldünk vissza
                return BadRequest("Nem lehet csatlakozni az adatbázishoz!");
            }
        }
    }
}