namespace BookLibrary.API.Models
{
    public class ListBooks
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
}
