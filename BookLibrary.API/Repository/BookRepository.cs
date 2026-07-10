using BookLibrary.API.Data;
using BookLibrary.API.Models;
using Microsoft.EntityFrameworkCore;

namespace BookLibrary.API.Repository
{
    public class BookRepository : IBookRepository
    {
        private readonly AppDBContext _context;

        public BookRepository(AppDBContext context)
        {
            _context = context;
        }

        //listar todos los libros
        public async Task<List<Book>> GetAllBooksAsync()
        {
            return await _context.Books.AsNoTracking().ToListAsync();
        }

        //listar un libro por su codigo
        public async Task<Book?> GetBookByCodigoAsync(string codigo)
        {
            return await _context.Books.AsNoTracking().FirstOrDefaultAsync(b => b.Codigo == codigo);
        }

        //listar un libro por su titulo
        public async Task<List<Book>> GetBooksByTituloAsync(string titulo)
        {
            return await _context.Books.AsNoTracking().Where(b => b.Titulo.Contains(titulo)).ToListAsync();
        }

        //crear un libro
        public async Task<Book> AddBookAsync(Book book)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return book;
        }

        //actualizar un libro
        public async Task<Book?> UpdateBookAsync(Book book)
        {
            var existingBook = await _context.Books.FindAsync(book.Codigo);
            if (existingBook == null)
            {
                return null;
            }
            existingBook.Titulo = book.Titulo;
            existingBook.Autor = book.Autor;
            existingBook.Year = book.Year;
            existingBook.Publisher = book.Publisher;
            existingBook.ImageUrl = book.ImageUrl;
            existingBook.Estado = book.Estado;
            await _context.SaveChangesAsync();
            return existingBook;
        }

        //eliminar un libro
        public async Task<bool> DeleteBookAsync(string codigo)
        {
            var book = await _context.Books.FindAsync(codigo);
            if (book == null)
            {
                return false;
            }
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
