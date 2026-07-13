using BookLibrary.UI.Models;

namespace BookLibrary.UI.Services
{
    public class BookApiClient
    {
        private readonly HttpClient _httpClient;

        public BookApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<BookDTO>> GetAllBooksAsync()
        {
            var result = await _httpClient.GetFromJsonAsync<List<BookDTO>>("api/book");
            return result ?? new List<BookDTO>();
        }

        public async Task<List<BookSearched>> SearchByTitleAsync(string title)
        {
            var result = await _httpClient.GetFromJsonAsync<List<BookSearched>>(
                $"api/book/search?title={Uri.EscapeDataString(title)}");
            return result ?? new List<BookSearched>();
        }

        // GET api/book/detail?codigo=...
        public async Task<BookDTO?> GetBookByCodeAsync(string codigo)
        {
            var url = $"api/book/detail?codigo={Uri.EscapeDataString(codigo)}";
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<BookDTO>();
        }

        public async Task<BookDTO?> AddBookAsync(BookAddDTO dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/book", dto);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<BookDTO>();
        }

        public async Task<BookDTO?> LoanBookAsync(string codigo)
        {
            var url = $"api/book/loan?codigo={Uri.EscapeDataString(codigo)}";
            var response = await _httpClient.PutAsync(url, null); 
            if (!response.IsSuccessStatusCode)
                return null;
            return await response.Content.ReadFromJsonAsync<BookDTO>();
        }

        // PUT api/book?codigo=...
        public async Task<BookDTO?> EditBookAsync(string codigo, BookEditDTO dto)
        {
            var url = $"api/book?codigo={Uri.EscapeDataString(codigo)}";
            var response = await _httpClient.PutAsJsonAsync(url, dto);

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<BookDTO>();
        }

        // DELETE api/book?codigo=...
        public async Task<bool> DeleteBookAsync(string codigo)
        {
            var url = $"api/book?codigo={Uri.EscapeDataString(codigo)}";
            var response = await _httpClient.DeleteAsync(url);
            return response.IsSuccessStatusCode;
        }
    }
}