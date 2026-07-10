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

        // GET: /Book/Search
        public IActionResult Search()
        {
            return View(new List<BookSearched>());
        }

        // POST: /Book/Search
        [HttpPost]
        public async Task<IActionResult> Search(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                ModelState.AddModelError("", "Ingresá un título para buscar.");
                return View(new List<BookSearched>());
            }

            var resultados = await _apiClient.SearchByTitleAsync(title);
            ViewBag.Title = title;
            return View(resultados);
        }

        // POST: /Book/Add
        [HttpPost]
        public async Task<IActionResult> Add(BookAddDTO dto)
        {
            var libroCreado = await _apiClient.AddBookAsync(dto);

            if (libroCreado == null)
            {
                TempData["Error"] = "No se pudo agregar el libro.";
                return RedirectToAction(nameof(Search));
            }

            TempData["Success"] = $"'{libroCreado.Titulo}' agregado correctamente.";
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