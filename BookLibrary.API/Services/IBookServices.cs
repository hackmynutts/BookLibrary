using BookLibrary.API.DTO;
using BookLibrary.API.Models;

namespace BookLibrary.API.Services
{
    public interface IBookServices
    {
        Task<Book> GetBookByCodeAsync(string codigo);
        Task<List<BookSearched>> GetBooksByTitleAsync(string title);
        Task<List<BookDTO>> GetAllBooksAsync();
        Task<BookDTO> AddBookAsync(BookAddDTO dto);
        Task<BookDTO> UpdateBookAsync(string codigo, BookEditDTO dto);
        Task<BookDTO> LoanBookAsync(string codigo);
        Task<bool> DeleteBookAsync(string codigo);

    }
}
