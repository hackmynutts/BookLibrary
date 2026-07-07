using BookLibrary.API.Models;

namespace BookLibrary.API.Repository
{
    public interface IBookRepository
    {
        Task<List<Book>> GetAllBooksAsync();
        Task<Book?> GetBookByCodigoAsync(int codigo);
        Task<List<Book>> GetBooksByTituloAsync(string titulo);
        Task<Book> CreateBookAsync(Book book);
        Task<Book?> UpdateBookAsync(Book book);
        Task<bool> DeleteBookAsync(int id);

    }
}
