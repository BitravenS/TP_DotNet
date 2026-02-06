using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TP2.Models;
using TP2.Services;
using Microsoft.EntityFrameworkCore;
namespace TP2.Controllers
{
    public class MovieController : Controller
    {
        private readonly IMovieService _movieService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public MovieController(IMovieService movieService, IWebHostEnvironment webHostEnvironment)
        {
            _movieService = movieService;
            _webHostEnvironment = webHostEnvironment;
        }
        public async Task<IActionResult> Index(string? name, int? genreId, int? minStock, int? maxStock)
        {
            IEnumerable<Movie> movies;
            if (!string.IsNullOrWhiteSpace(name) || genreId.HasValue || minStock.HasValue || maxStock.HasValue)
            {
                movies = await _movieService.GetFilteredMoviesAsync(name, genreId, minStock, maxStock);
            }
            else
            {
                movies = await _movieService.GetAllMoviesAsync();
            }
            ViewData["CurrentPage"] = 1;
            ViewData["TotalPages"] = 1;
            ViewBag.ActionMovies = (await _movieService.GetActionMoviesWithStockAsync()).ToList();
            ViewBag.SortedMovies = (await _movieService.GetMoviesOrderedByDateAndNameAsync()).ToList();
            ViewBag.TotalMoviesCount = await _movieService.GetTotalMoviesCountAsync();
            ViewBag.SubscribedCustomers = (await _movieService.GetSubscribedCustomersWithHighDiscountAsync()).ToList();
            ViewBag.MovieWithGenres = (await _movieService.GetMoviesWithGenresAsync()).ToList();
            ViewBag.TopGenres = (await _movieService.GetTop3PopularGenresAsync()).ToList();
            var genres = await _movieService.GetAllGenresAsync();
            ViewBag.Genres = new SelectList(genres, "Id", "GenreName", genreId);
            ViewBag.FilterName = name;
            ViewBag.FilterMinStock = minStock;
            ViewBag.FilterMaxStock = maxStock;
            return View(movies);
        }
        public async Task<IActionResult> Create()
        {
            var genres = await _movieService.GetAllGenresAsync();
            ViewBag.Genres = new SelectList(genres, "Id", "GenreName");
            return View(new MovieVM());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MovieVM model, IFormFile photo)
        {
            if (photo == null)
            {
                var genres = await _movieService.GetAllGenresAsync();
                ViewBag.Genres = new SelectList(genres, "Id", "GenreName", model.movie.GenreId);
                return Content("File not uploaded");
            }
            try
            {
                var path = Path.Combine(_webHostEnvironment.WebRootPath, "images", photo.FileName);
                using (FileStream stream = new FileStream(path, FileMode.Create))
                {
                    photo.CopyTo(stream);
                }
                Movie movie = new Movie
                {
                    Name = model.movie.Name,
                    DateAjoutMovie = DateTime.Now,
                    ImageFile = photo.FileName,
                    GenreId = model.movie.GenreId,
                    Stock = model.movie.Stock
                };
                await _movieService.CreateMovieAsync(movie);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<IActionResult> Details(int id)
        {
            var movie = await _movieService.GetMovieByIdAsync(id);
            if (movie == null) return NotFound();
            return View(movie);
        }
        public async Task<IActionResult> Edit(int id)
        {
            var movie = await _movieService.GetMovieByIdAsync(id);
            if (movie == null) return NotFound();
            var genres = await _movieService.GetAllGenresAsync();
            ViewBag.Genres = new SelectList(genres, "Id", "GenreName", movie.GenreId);
            var model = new MovieVM { movie = movie };
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MovieVM model, IFormFile? photo)
        {
            if (id != model.movie.Id) return NotFound();
            var genres = await _movieService.GetAllGenresAsync();
            var genreExists = genres.Any(g => g.Id == model.movie.GenreId);
            if (!genreExists)
            {
                ModelState.AddModelError("movie.GenreId", "The selected genre does not exist.");
                ViewBag.Genres = new SelectList(genres, "Id", "GenreName", model.movie.GenreId);
                return View(model);
            }
            try
            {
                var movie = await _movieService.GetMovieByIdAsync(id);
                if (movie == null) return NotFound();
                movie.Name = model.movie.Name;
                movie.GenreId = model.movie.GenreId;
                movie.Stock = model.movie.Stock;
                movie.DateAjoutMovie = model.movie.DateAjoutMovie ?? movie.DateAjoutMovie;
                if (photo != null && photo.Length > 0)
                {
                    var path = Path.Combine(_webHostEnvironment.WebRootPath, "images", photo.FileName);
                    using (FileStream stream = new FileStream(path, FileMode.Create))
                    {
                        photo.CopyTo(stream);
                    }
                    movie.ImageFile = photo.FileName;
                }
                await _movieService.UpdateMovieAsync(movie);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                ViewBag.Genres = new SelectList(genres, "Id", "GenreName", model.movie.GenreId);
                return View(model);
            }
        }
        public async Task<IActionResult> Delete(int id)
        {
            var movie = await _movieService.GetMovieByIdAsync(id);
            if (movie == null) return NotFound();
            return View(movie);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _movieService.DeleteMovieAsync(id);
            if (!result) return NotFound();
            return RedirectToAction(nameof(Index));
        }
    }
}