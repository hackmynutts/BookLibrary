using BookLibrary.API.DTO;
using BookLibrary.API.Models;
using System.Text.Json;

namespace BookLibrary.API.Services
{
    public class OpenLibraryService
    {
        private readonly HttpClient _httpClient;
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public OpenLibraryService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Lista de resultados de busqueda 
        public async Task<List<BookSearched>> SearchBooksByTitleAsync(string title)
        {
            var url = $"api/SearchByTitle?title={Uri.EscapeDataString(title)}";
            var response = await _httpClient.GetAsync(url);

            // 404 = búsqueda sin resultados, no es un error técnico
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return new List<BookSearched>();

            response.EnsureSuccessStatusCode(); // acá sí explota si es un error real (500, etc.)

            var result = await response.Content.ReadFromJsonAsync<List<BookSearched>>(_jsonOptions);
            return result ?? new List<BookSearched>();
        }

        // Detalle de UN libro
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