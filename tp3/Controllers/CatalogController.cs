using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CineManager.Data;
using CineManager.Models;
using CineManager.Models.ViewModels;
using System.Linq;
using System.Threading.Tasks;
namespace CineManager.Controllers
{
    public class CatalogController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly int PageSize = 5;
        public CatalogController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }
        public async Task<IActionResult> Index(
            string sortBy = "Title",
            string sortOrder = "asc",
            string searchString = "",
            int page = 1)
        {
            ViewData["CurrentSort"] = sortBy;
            ViewData["CurrentOrder"] = sortOrder;
            ViewData["CurrentFilter"] = searchString;
            var moviesQuery = _context.Films.Include(m => m.Genre).AsQueryable();
            if (!string.IsNullOrEmpty(searchString))
            {
                moviesQuery = moviesQuery.Where(m =>
                    m.Title.Contains(searchString) ||
                    m.Description.Contains(searchString) ||
                    m.Genre.Name.Contains(searchString));
            }
            moviesQuery = sortBy switch
            {
                "Title" => sortOrder == "asc"
                    ? moviesQuery.OrderBy(m => m.Title)
                    : moviesQuery.OrderByDescending(m => m.Title),
                "ReleaseDate" => sortOrder == "asc"
                    ? moviesQuery.OrderBy(m => m.ReleaseDate)
                    : moviesQuery.OrderByDescending(m => m.ReleaseDate),
                "Rating" => sortOrder == "asc"
                    ? moviesQuery.OrderBy(m => m.Rating)
                    : moviesQuery.OrderByDescending(m => m.Rating),
                _ => moviesQuery.OrderBy(m => m.Title)
            };
            var totalCount = await moviesQuery.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)PageSize);
            var movies = await moviesQuery
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
            var model = new FilmListViewModel
            {
                Films = movies,
                CurrentPage = page,
                TotalPages = totalPages,
                SortBy = sortBy,
                SortOrder = sortOrder,
                SearchString = searchString
            };
            return View(model);
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();
            var movie = await _context.Films
                .Include(m => m.Genre)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null)
                return NotFound();
            return View(movie);
        }
        public IActionResult Create()
        {
            ViewBag.Genres = _context.Genres.ToList();
            return View(new FilmVM());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FilmVM viewModel)
        {
            ViewBag.Genres = _context.Genres.ToList();
            ModelState.Remove("Film.Genre");
            if (!ModelState.IsValid)
            {
                ViewBag.Errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                return View(viewModel);
            }
            try
            {
                if (viewModel.Photo != null && viewModel.Photo.Length > 0)
                {
                    var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                    Directory.CreateDirectory(uploadsFolder);
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(viewModel.Photo.FileName);
                    var filePath = Path.Combine(uploadsFolder, fileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await viewModel.Photo.CopyToAsync(fileStream);
                    }
                    viewModel.Film.ImageFile = fileName;
                }
                viewModel.Film.DateAjoutFilm = DateTime.Now;
                _context.Films.Add(viewModel.Film);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                var errors = new List<string> { $"Erreur lors de la création du film: {ex.Message}" };
                if (ex.InnerException != null) errors.Add(ex.InnerException.Message);
                ViewBag.Errors = errors;
                return View(viewModel);
            }
        }
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();
            var movie = await _context.Films.FindAsync(id);
            if (movie == null)
                return NotFound();
            ViewBag.Genres = _context.Genres.ToList();
            return View(movie);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Film movie, IFormFile? Photo, bool RemoveImage = false)
        {
            if (id != movie.Id)
                return NotFound();
            ViewBag.Genres = _context.Genres.ToList();
            ModelState.Remove("Genre");
            if (!ModelState.IsValid)
            {
                ViewBag.Errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                return View(movie);
            }
            try
            {
                var existingFilm = await _context.Films
                    .AsNoTracking()
                    .FirstOrDefaultAsync(m => m.Id == id);
                if (existingFilm == null)
                    return NotFound();
                if (RemoveImage && !string.IsNullOrEmpty(existingFilm.ImageFile))
                {
                    var oldImagePath = Path.Combine(_webHostEnvironment.WebRootPath, "images", existingFilm.ImageFile);
                    if (System.IO.File.Exists(oldImagePath))
                    {
                        System.IO.File.Delete(oldImagePath);
                    }
                    movie.ImageFile = null;
                }
                else if (Photo != null && Photo.Length > 0)
                {
                    var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                    Directory.CreateDirectory(uploadsFolder);
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(Photo.FileName);
                    var filePath = Path.Combine(uploadsFolder, fileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await Photo.CopyToAsync(fileStream);
                    }
                    if (!string.IsNullOrEmpty(existingFilm.ImageFile))
                    {
                        var oldImagePath = Path.Combine(_webHostEnvironment.WebRootPath, "images", existingFilm.ImageFile);
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }
                    movie.ImageFile = fileName;
                }
                else
                {
                    movie.ImageFile = existingFilm.ImageFile;
                }
                movie.DateAjoutFilm = existingFilm.DateAjoutFilm;
                _context.Update(movie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FilmExists(movie.Id))
                    return NotFound();
                throw;
            }
            catch (Exception ex)
            {
                var errors = new List<string> { $"Erreur lors de la modification: {ex.Message}" };
                if (ex.InnerException != null) errors.Add(ex.InnerException.Message);
                ViewBag.Errors = errors;
                return View(movie);
            }
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();
            var movie = await _context.Films
                .Include(m => m.Genre)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null)
                return NotFound();
            return View(movie);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var movie = await _context.Films.FindAsync(id);
                if (movie != null)
                {
                    if (!string.IsNullOrEmpty(movie.ImageFile))
                    {
                        var imagePath = Path.Combine(_webHostEnvironment.WebRootPath, "images", movie.ImageFile);
                        if (System.IO.File.Exists(imagePath))
                        {
                            System.IO.File.Delete(imagePath);
                        }
                    }
                    _context.Films.Remove(movie);
                    await _context.SaveChangesAsync();
                }
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Erreur lors de la suppression: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }
        private bool FilmExists(int id)
        {
            return _context.Films.Any(e => e.Id == id);
        }
    }
}