namespace BookLibrary.OL_API.DTO
{
    // ===== Búsqueda (lista) =====
    public class OpenLibrarySearchResponse
    {
        public int numFound { get; set; }
        public List<OpenLibraryDoc> docs { get; set; } = new();
    }

    public class OpenLibraryDoc
    {
        public string key { get; set; } = string.Empty;
        public string? title { get; set; }
        public List<string>? author_name { get; set; }
        public int? first_publish_year { get; set; }
        public List<string>? publisher { get; set; }
        public int? cover_i { get; set; }
    }

    public class BookSearchResultDTO
    {
        public string Codigo { get; set; } = string.Empty;
        public string Titulo { get; set; } = string.Empty;
        public string Autor { get; set; } = string.Empty;
        public int Year { get; set; }
        public string Publisher { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
    }

    // ===== Detalle (único libro) =====
    public class OpenLibraryWorkDetail
    {
        public string? title { get; set; }
        public List<OpenLibraryAuthorRef>? authors { get; set; }
        public List<int>? covers { get; set; }
    }

    public class OpenLibraryAuthorRef
    {
        public OpenLibraryAuthorKey? author { get; set; }
    }

    public class OpenLibraryAuthorKey
    {
        public string key { get; set; } = string.Empty; // ej: "/authors/OL229294A"
    }

    public class OpenLibraryAuthorDetail
    {
        public string? name { get; set; }
    }

    public class OpenLibraryEditionsResponse
    {
        public List<OpenLibraryEdition> entries { get; set; } = new();
    }

    public class OpenLibraryEdition
    {
        public List<string>? publishers { get; set; }
        public string? publish_date { get; set; }
        public List<int>? covers { get; set; }
    }

    public class BookDetailDTO
    {
        public string Codigo { get; set; } = string.Empty;
        public string Titulo { get; set; } = string.Empty;
        public string Autor { get; set; } = string.Empty;
        public int Year { get; set; }
        public string Publisher { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
    }
}