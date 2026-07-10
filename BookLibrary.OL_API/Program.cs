using BookLibrary.OL_API.DTO;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient();




var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.MapGet("/api/SearchByTitle", async (string title, IHttpClientFactory httpFactory) =>
{
    if (string.IsNullOrWhiteSpace(title))
        return Results.BadRequest("El parámetro 'title' es requerido.");

    var http = httpFactory.CreateClient();
    var url = $"https://openlibrary.org/search.json?title={Uri.EscapeDataString(title)}&fields=key,title,author_name,first_publish_year,publisher,cover_i&limit=10";

    var response = await http.GetAsync(url);

    if (!response.IsSuccessStatusCode)
        return Results.StatusCode((int)response.StatusCode);

    var data = await response.Content.ReadFromJsonAsync<OpenLibrarySearchResponse>();

    if (data == null || data.docs.Count == 0)
        return Results.NotFound($"No se encontraron libros con el título '{title}'.");

    var resultados = data.docs.Select(doc => new BookSearchResultDTO
    {
        Codigo = doc.key,
        Titulo = doc.title ?? "Sin título",
        Autor = doc.author_name?.FirstOrDefault() ?? "Autor desconocido",
        Year = doc.first_publish_year ?? 0,
        Publisher = doc.publisher?.FirstOrDefault() ?? string.Empty,
        ImageUrl = doc.cover_i.HasValue
            ? $"https://covers.openlibrary.org/b/id/{doc.cover_i}-M.jpg"
            : string.Empty
    }).ToList();

    return Results.Ok(resultados);
})
.WithName("SearchByTitle");

app.MapGet("/api/GetBookDetail", async (
    string key,
    IHttpClientFactory httpFactory,
    int? year,
    string? publisher,
    string? imageUrl) =>
{
    if (string.IsNullOrWhiteSpace(key))
        return Results.BadRequest("El parámetro 'key' es requerido.");

    var http = httpFactory.CreateClient();

    // --- llamada al endpoint de book ---
    var bookResponse = await http.GetAsync($"https://openlibrary.org{key}.json");

    if (!bookResponse.IsSuccessStatusCode)
        return Results.NotFound($"No se encontró el libro con el codigo de libro: '{key}'.");

    var book = await bookResponse.Content.ReadFromJsonAsync<OpenLibraryWorkDetail>();
    if (book == null)
        return Results.NotFound($"No se encontró el libro con el codigo de libro: '{key}'.");

    // --- consultar autor real ---
    string autor = "Autor desconocido";
    var authorKey = book.authors?.FirstOrDefault()?.author?.key;
    if (!string.IsNullOrWhiteSpace(authorKey))
    {
        var authorResponse = await http.GetAsync($"https://openlibrary.org{authorKey}.json");
        if (authorResponse.IsSuccessStatusCode)
        {
            var authorData = await authorResponse.Content.ReadFromJsonAsync<OpenLibraryAuthorDetail>();
            autor = authorData?.name ?? autor;
        }
    }

    int? coverId = book.covers?.FirstOrDefault();
    var resultImageUrl = coverId.HasValue
        ? $"https://covers.openlibrary.org/b/id/{coverId}-M.jpg"
        : (imageUrl ?? string.Empty);

    var resultado = new BookDetailDTO
    {
        Codigo = key,
        Titulo = book.title ?? "Sin título",
        Autor = autor,
        Year = year ?? 0,
        Publisher = publisher ?? string.Empty,
        ImageUrl = resultImageUrl
    };

    return Results.Ok(resultado);
})
.WithName("GetBookDetail");


app.UseHttpsRedirection();

app.Run();

