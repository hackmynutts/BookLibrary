using BookLibrary.API.Models;

namespace BookLibrary.API.DTO
{
    public class BookAddDTO
    {
        public required string Codigo { get; set; }
        public required string Titulo { get; set; }
        public required string Autor { get; set; }
        public int Year { get; set; }
        public string Publisher { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
    }
}
