using Microsoft.AspNetCore.Mvc;
using TP2.Models;
using TP2.Services;
namespace TP2.Controllers
{
    public class GenreController : Controller
    {
        private readonly IGenreService _genreService;
        public GenreController(IGenreService genreService)
        {
            _genreService = genreService;
        }
        public async Task<IActionResult> Index(string? name)
        {
            var genres = await _genreService.GetAllGenresAsync();
            if (!string.IsNullOrWhiteSpace(name))
            {
                genres = genres.Where(g => g.GenreName.Contains(name));
            }
            ViewBag.FilterName = name;
            return View(genres);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Genre genre)
        {
            if (ModelState.IsValid)
            {
                await _genreService.CreateGenreAsync(genre);
                return RedirectToAction(nameof(Index));
            }
            return View(genre);
        }
        public async Task<IActionResult> Edit(int id)
        {
            var genre = await _genreService.GetGenreByIdAsync(id);
            if (genre == null) return NotFound();
            return View(genre);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Genre genre)
        {
            if (id != genre.Id) return NotFound();
            if (ModelState.IsValid)
            {
                await _genreService.UpdateGenreAsync(genre);
                return RedirectToAction(nameof(Index));
            }
            return View(genre);
        }
        public async Task<IActionResult> Delete(int id)
        {
            var genre = await _genreService.GetGenreByIdAsync(id);
            if (genre == null) return NotFound();
            return View(genre);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _genreService.DeleteGenreAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}