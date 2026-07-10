using System.Net.Http.Json;
using BookLibrary.API.DTO;
using BookLibrary.API.Models;

namespace BookLibrary.API.Services
{
    public class OpenLibraryService 
    {
        private readonly HttpClient _httpClient;

        public OpenLibraryService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Lista de resultados de búsqueda (para mostrarle al usuario)
        public async Task<List<BookSearched>> SearchBooksByTitleAsync(string title)
        {
            var response = await _httpClient.GetFromJsonAsync<List<BookSearched>>(
                $"api/SearchByTitle?title={Uri.EscapeDataString(title)}");
            return response ?? new List<BookSearched>();
        }

        // Detalle de UN libro, ya como Book (modelo), para el TemplateAddService
        public async Task<Book> GetBookDetailAsync(string codigo, int? year, string? publisher, string? imageUrl)
        {
            var url = $"api/GetBookDetail?key={Uri.EscapeDataString(codigo)}"
                     + (year.HasValue ? $"&year={year}" : "")
                     + (!string.IsNullOrWhiteSpace(publisher) ? $"&publisher={Uri.EscapeDataString(publisher)}" : "")
                     + (!string.IsNullOrWhiteSpace(imageUrl) ? $"&imageUrl={Uri.EscapeDataString(imageUrl)}" : "");

            var detalle = await _httpClient.GetFromJsonAsync<BookAddDTO>(url);

            if (detalle == null)
                throw new KeyNotFoundException($"No se encontró el libro con código {codigo}");

            return new Book
            {
                Codigo = detalle.Codigo,
                Titulo = detalle.Titulo,
                Autor = detalle.Autor,
                Year = detalle.Year,
                Publisher = detalle.Publisher,
                ImageUrl = detalle.ImageUrl,
                Estado = Estado.Disponible
            };
        }
    }
}