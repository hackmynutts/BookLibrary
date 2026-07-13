using BookLibrary.API.DTO;
using BookLibrary.API.Models;
using BookLibrary.API.Repository;

namespace BookLibrary.API.Services
{
    public class BookServices : TemplateAddService<BookAddDTO, Book, BookDTO>, IBookServices
    {
        private readonly IBookRepository _repository;
        private readonly OpenLibraryService _openLibraryService;
        public BookServices(IBookRepository repository, OpenLibraryService openLibraryService)
        {
            _repository = repository;
            _openLibraryService = openLibraryService;
        }

        // obtener un libro por su código
        public async Task<Book> GetBookByCodeAsync(string codigo)
        {
            Book? libro = await _repository.GetBookByCodigoAsync(codigo);
            if (libro == null)
            {
                throw new KeyNotFoundException($"No se encontró el libro con código {codigo}");
            }
            return new Book
            {
                Codigo = libro.Codigo,
                Titulo = libro.Titulo,
                Autor = libro.Autor,
                Year = libro.Year,
                Publisher = libro.Publisher,
                ImageUrl = libro.ImageUrl,
                Estado = libro.Estado
            };
        }

        //LISTA DE LIBROS POR TITULO
        public async Task<List<BookSearched>> GetBooksByTitleAsync(string title)
        {
            return await _openLibraryService.SearchBooksByTitleAsync(title);
        }

        //lista de libros
        public async Task<List<BookDTO>> GetAllBooksAsync()
        {
            List<Book> libros = await _repository.GetAllBooksAsync();
            return libros.Select(libro => new BookDTO
            {
                Codigo = libro.Codigo,
                Titulo = libro.Titulo,
                Autor = libro.Autor,
                Year = libro.Year,
                Publisher = libro.Publisher,
                ImageUrl = libro.ImageUrl,
                Estado = libro.Estado
            }).ToList();
        }

        // agregar un libro
        public async Task<BookDTO> AddBookAsync(BookAddDTO dto)
        {
            return await AddAsync(dto);
        }

        //editar un libro
        public async Task<BookDTO> UpdateBookAsync(string codigo, BookEditDTO dto)
        {
            Book? existingBook = await _repository.GetBookByCodigoAsync(codigo);
            if (existingBook == null)
            {
                throw new KeyNotFoundException($"No se encontró el libro con código {codigo}");
            }
            existingBook.Autor = dto.Autor;
            existingBook.Year = dto.Year;
            existingBook.Publisher = dto.Publisher;
            existingBook.ImageUrl = dto.ImageUrl;
            existingBook.Estado = dto.Estado;
            Book? updatedBook = await _repository.UpdateBookAsync(existingBook);
            if (updatedBook == null)
            {
                throw new Exception("Error al actualizar el libro");
            }
            return new BookDTO
            {
                Codigo = updatedBook.Codigo,
                Titulo = updatedBook.Titulo,
                Autor = updatedBook.Autor,
                Year = updatedBook.Year,
                Publisher = updatedBook.Publisher,
                ImageUrl = updatedBook.ImageUrl,
                Estado = updatedBook.Estado
            };
        }

        //prestar un libro
        public async Task<BookDTO> LoanBookAsync(string codigo)
        {
            Book? existingBook = await _repository.GetBookByCodigoAsync(codigo);
            if (existingBook == null)
                throw new KeyNotFoundException($"No se encontró el libro con código {codigo}");

            existingBook.Estado = Estado.Prestado;

            Book? updatedBook = await _repository.UpdateBookAsync(existingBook);
            if (updatedBook == null)
                throw new Exception("Error al actualizar el libro");

            return new BookDTO
            {
                Codigo = updatedBook.Codigo,
                Titulo = updatedBook.Titulo,
                Autor = updatedBook.Autor,
                Year = updatedBook.Year,
                Publisher = updatedBook.Publisher,
                ImageUrl = updatedBook.ImageUrl,
                Estado = updatedBook.Estado
            };
        }

        //eliminar un libro
        public async Task<bool> DeleteBookAsync(string codigo)
        {
            return await _repository.DeleteBookAsync(codigo);
        }

        protected override async Task<Book> GetExternalDataAsync(BookAddDTO dto)
        {
            return await _openLibraryService.GetBookDetailAsync(
                dto.Codigo,
                dto.Year,
                dto.Publisher,
                dto.ImageUrl);
        }

        protected override async Task<Book> SaveAsync(Book model)
        {
            return await _repository.AddBookAsync(model);
        }

        protected override BookDTO MapToResultDTO(Book model)
        {
            return new BookDTO
            {
                Codigo = model.Codigo,
                Titulo = model.Titulo,
                Autor = model.Autor,
                Year = model.Year,
                Publisher = model.Publisher,
                ImageUrl = model.ImageUrl,
                Estado = model.Estado
            };
        }
    }
}
