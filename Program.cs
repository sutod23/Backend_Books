using Microsoft.EntityFrameworkCore; // Entity Framework dolgok
using SutoD_BooksWebApi.Models; // Models mappa osztályai
using System.Text.Json.Serialization; // ReferenceHandler miatt kell

namespace SutoD_BooksWebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Controllerök hozzáadása
            // + JSON körkörös hivatkozás hibák kikapcsolása
            builder.Services.AddControllers().AddJsonOptions(x =>
                x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

            // Adatbázis kapcsolat regisztrálása
            // Ettõl tud mûködni a LibrarydbContext a controllerekben
            builder.Services.AddDbContext<LibrarydbContext>();

            // Swagger szolgáltatás
            // API teszteléshez kell
            builder.Services.AddEndpointsApiExplorer();

            // Swagger generálás
            builder.Services.AddSwaggerGen();

            builder.Services.AddCors(c =>
            {
                c.AddPolicy("AllowOrigin", options =>
                    options.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
            });

            var app = builder.Build();

            // Fejlesztõi módban Swagger bekapcsolása
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // HTTPS használata
            app.UseHttpsRedirection();

            app.UseCors(options =>
    options.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());

            // Jogosultság kezelés
            app.UseAuthorization();

            // Controllerök endpointjainak aktiválása
            app.MapControllers();

            // Program indítása
            app.Run();
        }
    }
}