using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SutoD_BooksWebApi.Models;

namespace SutoD_BooksWebApi.Controllers
{
    // az endpoint alap útvonala:
    // api/books
    [Route("api/[controller]")]

    // API controllerként működik
    [ApiController]
    public class BooksController : Controller
    {
        // privát adatbázis kapcsolat változó
        // ezen keresztül érjük el a táblákat
        private readonly LibrarydbContext _context;

        // konstruktor
        // automatikusan megkapja az adatbázis kapcsolatot
        public BooksController(LibrarydbContext context)
        {
            _context = context;
        }

        // GET kérés
        // teljes útvonal:
        // api/books/feladat10
        [HttpGet("feladat10")]
        public async Task<ActionResult<IEnumerable<Book>>> Feladat10()
        {
            try
            {
                // lekérjük az összes könyvet a Books táblából
                // ToListAsync() -> listává alakítja az eredményt
                var books = await _context.Books.ToListAsync();

                // 200 OK válasz
                // visszaküldi JSON formátumban az adatokat
                return Ok(books);
            }
            catch (Exception ex)
            {
                // ha hiba történik
                // pl nincs adatbázis kapcsolat

                // 400-as hibakódot küld vissza
                // a hibaüzenettel együtt
                return BadRequest(ex.Message);
            }
        }

        // POST kérés
        // URL:
        // api/books/feladat13?uid=FKB3F4FEA09CE43C
        [HttpPost("feladat13")]
        public async Task<ActionResult> Feladat13(string uid, [FromBody] Book book)
        {
            try
            {
                // jogosultság ellenőrzése
                if (uid != "FKB3F4FEA09CE43C")
                {
                    return Unauthorized("Nincs jogosultsága új könyv felvételéhez!");
                }

                // új könyv hozzáadása
                _context.Books.Add(book);

                // mentés adatbázisba
                await _context.SaveChangesAsync();

                // sikeres létrehozás
                return StatusCode(201, "Könyv hozzáadása sikeresen megtörtént.");
            }
            catch (Exception ex)
            {
                // hiba esetén
                return BadRequest(ex.Message);
            }
        }
    }
}