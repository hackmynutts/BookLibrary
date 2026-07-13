using BookLibrary.UI.Models;
using BookLibrary.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookLibrary.UI.Controllers
{
    public class BookController : Controller
    {
        private readonly BookApiClient _apiClient;

        public BookController(BookApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        // GET: /Book
        public async Task<IActionResult> Index()
        {
            var libros = await _apiClient.GetAllBooksAsync();
            return View(libros);
        }
        // GET: /Book
        public async Task<IActionResult> Details(string codigo)
        {
            var libro = await _apiClient.GetBookByCodeAsync(codigo);
            return View(libro);
        }

        // GET: /Book/Search
        [HttpGet]
        [ActionName("Search")]
        public async Task<IActionResult> SearchGet(string? title)
        {
            if (string.IsNullOrWhiteSpace(title))
                return View("Search", new List<BookSearched>());

            var resultados = await _apiClient.SearchByTitleAsync(title);
            ViewBag.Title = title;
            return View("Search", resultados);
        }

        // POST: /Book/Search
        [HttpPost]
        [ActionName("Search")]
        public async Task<IActionResult> SearchPost(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                ModelState.AddModelError("", "Ingresá un título para buscar.");
                return View("Search", new List<BookSearched>());
            }

            var resultados = await _apiClient.SearchByTitleAsync(title);
            ViewBag.Title = title;
            return View("Search", resultados);
        }

        // POST: /Book/Add
        [HttpPost]
        public async Task<IActionResult> Add(BookAddDTO dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Datos inválidos. Por favor, revisá el formulario.";
                return RedirectToAction("Search", new { title = dto.Titulo });
            }

            if (dto.Year < 1800)
            {
                TempData["Error"] = $"No se puede agregar '{dto.Titulo}': el año ({dto.Year}) es anterior a 1800.";
                return RedirectToAction("Search", new { title = dto.Titulo });
            }

            var libroCreado = await _apiClient.AddBookAsync(dto);

            if (libroCreado == null)
            {
                TempData["Error"] = "No se pudo agregar el libro.";
                return RedirectToAction("Search", new { title = dto.Titulo });
            }

            TempData["Success"] = $"'{libroCreado.Titulo}' agregado correctamente.";
            return RedirectToAction(nameof(Index));
        }
        // POST: /Book/Loan
        [HttpPost]
        public async Task<IActionResult> Loan(string codigo)
        {
            var libroPrestado = await _apiClient.LoanBookAsync(codigo);

            if (libroPrestado == null)
            {
                TempData["Error"] = "No se pudo prestar el libro.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = $"'{libroPrestado.Titulo}' prestado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Book/Edit?codigo=...
        public async Task<IActionResult> Edit(string codigo)
        {
            var libro = await _apiClient.GetBookByCodeAsync(codigo);
            if (libro == null)
            {
                TempData["Error"] = "No se encontró el libro.";
                return RedirectToAction(nameof(Index));
            }
            return View(libro);
        }

        // POST: /Book/Edit
        [HttpPost]
        public async Task<IActionResult> Edit(string codigo, BookEditDTO dto)
        {
            var libroActualizado = await _apiClient.EditBookAsync(codigo, dto);

            if (libroActualizado == null)
            {
                TempData["Error"] = "No se pudo actualizar el libro.";
                return RedirectToAction(nameof(Edit), new { codigo });
            }

            TempData["Success"] = $"'{libroActualizado.Titulo}' actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Book/Delete
        [HttpPost]
        public async Task<IActionResult> Delete(string codigo)
        {
            var eliminado = await _apiClient.DeleteBookAsync(codigo);

            TempData[eliminado ? "Success" : "Error"] = eliminado
                ? "Libro eliminado correctamente."
                : "No se pudo eliminar el libro.";

            return RedirectToAction(nameof(Index));
        }
    }
}