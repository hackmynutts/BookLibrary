namespace BookLibrary.API.Models
{
    public class BookSearched
    {
        public string Codigo { get; set; } = string.Empty;
        public string Titulo { get; set; } = string.Empty;
        public string Autor { get; set; } = string.Empty;
        public int Year { get; set; }
        public string Publisher { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
    }
}
