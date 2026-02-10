using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CineManager.Data;
using CineManager.Models;
using CineManager.Models.ViewModels;
using System.Linq;
using System.Threading.Tasks;
namespace CineManager.Controllers
{
    public class ClientsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly int PageSize = 10;
        public ClientsController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index(string searchString = "", int page = 1)
        {
            ViewData["CurrentFilter"] = searchString;
            var customersQuery = _context.Clients
                .Include(c => c.MembershipType)
                .AsQueryable();
            if (!string.IsNullOrEmpty(searchString))
            {
                customersQuery = customersQuery.Where(c =>
                    c.FirstName.Contains(searchString) ||
                    c.LastName.Contains(searchString) ||
                    c.Email.Contains(searchString));
            }
            var totalCount = await customersQuery.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)PageSize);
            var customers = await customersQuery
                .OrderBy(c => c.LastName)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
            var model = new ClientListViewModel
            {
                Clients = customers,
                CurrentPage = page,
                TotalPages = totalPages,
                SearchString = searchString
            };
            return View(model);
        }
        public IActionResult Create()
        {
            ViewBag.MembershipTypes = _context.MembershipTypes.ToList();
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Client customer)
        {
            ViewBag.MembershipTypes = _context.MembershipTypes.ToList();
            ModelState.Remove("MembershipType");
            if (!ModelState.IsValid)
            {
                ViewBag.Errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                return View(customer);
            }
            try
            {
                customer.RegistrationDate = DateTime.Now;
                _context.Clients.Add(customer);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Errors = new List<string> { $"Erreur lors de la création du client: {ex.Message}" };
                return View(customer);
            }
        }
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();
            var customer = await _context.Clients.FindAsync(id);
            if (customer == null)
                return NotFound();
            ViewBag.MembershipTypes = _context.MembershipTypes.ToList();
            return View(customer);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Client customer)
        {
            if (id != customer.Id)
                return NotFound();
            ViewBag.MembershipTypes = _context.MembershipTypes.ToList();
            ModelState.Remove("MembershipType");
            if (!ModelState.IsValid)
            {
                ViewBag.Errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                return View(customer);
            }
            try
            {
                _context.Update(customer);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Errors = new List<string> { $"Erreur lors de la modification: {ex.Message}" };
                return View(customer);
            }
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();
            var customer = await _context.Clients
                .Include(c => c.MembershipType)
                .FirstOrDefaultAsync(c => c.Id == id);
            if (customer == null)
                return NotFound();
            return View(customer);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var customer = await _context.Clients.FindAsync(id);
                if (customer != null)
                {
                    _context.Clients.Remove(customer);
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
    }
}
