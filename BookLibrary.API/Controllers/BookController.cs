using BookLibrary.API.DTO;
using BookLibrary.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookLibrary.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IBookServices _bookServices;

        public BookController(IBookServices bookServices)
        {
            _bookServices = bookServices;
        }

        // GET: api/book
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var libros = await _bookServices.GetAllBooksAsync();
            return Ok(libros);
        }

        // GET: api/book/detail?codigo=/works/OL18108064W
        [HttpGet("detail")]
        public async Task<IActionResult> GetByCodigo([FromQuery] string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo))
                return BadRequest("El parámetro 'codigo' es requerido.");

            try
            {
                var libro = await _bookServices.GetBookByCodeAsync(codigo);
                return Ok(libro);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        // GET: api/book/search?title=dune
        [HttpGet("search")]
        public async Task<IActionResult> SearchByTitle([FromQuery] string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                return BadRequest("El parámetro 'title' es requerido.");

            var resultados = await _bookServices.GetBooksByTitleAsync(title);
            return Ok(resultados);
        }

        // POST: api/book
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] BookAddDTO dto)
        {
            var libroCreado = await _bookServices.AddBookAsync(dto);
            return CreatedAtAction(
                nameof(GetByCodigo),
                new { codigo = libroCreado.Codigo },
                libroCreado);
        }

        // PUT: api/book?codigo=/works/OL18108064W
        [HttpPut]
        public async Task<IActionResult> Update([FromQuery] string codigo, [FromBody] BookEditDTO dto)
        {
            if (string.IsNullOrWhiteSpace(codigo))
                return BadRequest("El parámetro 'codigo' es requerido.");

            try
            {
                var libroActualizado = await _bookServices.UpdateBookAsync(codigo, dto);
                return Ok(libroActualizado);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPut("loan")]
        public async Task<IActionResult> Loan([FromQuery] string codigo)
        {
            try
            {
                var libroPrestado = await _bookServices.LoanBookAsync(codigo);
                return Ok(libroPrestado);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        // DELETE: api/book?codigo=/works/OL18108064W
        [HttpDelete]
        public async Task<IActionResult> Delete([FromQuery] string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo))
                return BadRequest("El parámetro 'codigo' es requerido.");

            var eliminado = await _bookServices.DeleteBookAsync(codigo);
            if (!eliminado)
                return NotFound($"No se encontró el libro con código {codigo}");

            return NoContent();
        }
    }
}