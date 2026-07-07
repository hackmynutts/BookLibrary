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
        public async Task<Book?> GetBookByCodigoAsync(int codigo)
        {
            return await _context.Books.AsNoTracking().FirstOrDefaultAsync(b => b.codigo == codigo);
        }

        //listar un libro por su titulo
        public async Task<List<Book>> GetBooksByTituloAsync(string titulo)
        {
            return await _context.Books.AsNoTracking().Where(b => b.titulo.Contains(titulo)).ToListAsync();
        }

        //crear un libro
        public async Task<Book> CreateBookAsync(Book book)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return book;
        }

        //actualizar un libro
        public async Task<Book?> UpdateBookAsync(Book book)
        {
            var existingBook = await _context.Books.FindAsync(book.codigo);
            if (existingBook == null)
            {
                return null;
            }
            existingBook.titulo = book.titulo;
            existingBook.autor = book.autor;
            existingBook.year = book.year;
            existingBook.producer = book.producer;
            existingBook.Estado = book.Estado;
            await _context.SaveChangesAsync();
            return existingBook;
        }

        //eliminar un libro
        public async Task<bool> DeleteBookAsync(int codigo)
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
