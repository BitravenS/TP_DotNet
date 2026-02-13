using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AssetStore.Data;
using AssetStore.Models;
using AssetStore.Models.ViewModels;
using System.Linq;
using System.Threading.Tasks;
namespace AssetStore.Controllers
{
    public class InventoryController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly int PageSize = 5;
        public InventoryController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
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
            var moviesQuery = _context.Items.Include(m => m.Genre).AsQueryable();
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
            var model = new ItemListViewModel
            {
                Items = movies,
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
            var movie = await _context.Items
                .Include(m => m.Genre)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null)
                return NotFound();
            return View(movie);
        }
        public IActionResult Create()
        {
            ViewBag.Genres = _context.Genres.ToList();
            return View(new ItemVM());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ItemVM viewModel)
        {
            ViewBag.Genres = _context.Genres.ToList();
            ModelState.Remove("Item.Genre");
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
                    viewModel.Item.ImageFile = fileName;
                }
                viewModel.Item.DateAjoutItem = DateTime.Now;
                _context.Items.Add(viewModel.Item);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Errors = new List<string> { 
                    $"Erreur lors de la création du film: {ex.Message}",
                    ex.InnerException?.Message
                };
                return View(viewModel);
            }
        }
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();
            var movie = await _context.Items.FindAsync(id);
            if (movie == null)
                return NotFound();
            ViewBag.Genres = _context.Genres.ToList();
            return View(movie);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Item movie, IFormFile? Photo, bool RemoveImage = false)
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
                var existingItem = await _context.Items
                    .AsNoTracking()
                    .FirstOrDefaultAsync(m => m.Id == id);
                if (existingItem == null)
                    return NotFound();
                if (RemoveImage && !string.IsNullOrEmpty(existingItem.ImageFile))
                {
                    var oldImagePath = Path.Combine(_webHostEnvironment.WebRootPath, "images", existingItem.ImageFile);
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
                    if (!string.IsNullOrEmpty(existingItem.ImageFile))
                    {
                        var oldImagePath = Path.Combine(_webHostEnvironment.WebRootPath, "images", existingItem.ImageFile);
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }
                    movie.ImageFile = fileName;
                }
                else
                {
                    movie.ImageFile = existingItem.ImageFile;
                }
                movie.DateAjoutItem = existingItem.DateAjoutItem;
                _context.Update(movie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ItemExists(movie.Id))
                    return NotFound();
                throw;
            }
            catch (Exception ex)
            {
                ViewBag.Errors = new List<string> { 
                    $"Erreur lors de la modification: {ex.Message}",
                    ex.InnerException?.Message
                };
                return View(movie);
            }
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();
            var movie = await _context.Items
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
                var movie = await _context.Items.FindAsync(id);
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
                    _context.Items.Remove(movie);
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
        private bool ItemExists(int id)
        {
            return _context.Items.Any(e => e.Id == id);
        }
    }
}