using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CineManager.Data;
using CineManager.Models;
using System.Linq;
using System.Threading.Tasks;
namespace CineManager.Controllers
{
    public class MembershipTypesController : Controller
    {
        private readonly ApplicationDbContext _context;
        public MembershipTypesController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var membershipTypes = await _context.MembershipTypes.ToListAsync();
            return View(membershipTypes);
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();
            var membershipType = await _context.MembershipTypes
                .Include(m => m.Clients)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (membershipType == null)
                return NotFound();
            return View(membershipType);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MembershipType membershipType)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                return View(membershipType);
            }
            try
            {
                _context.MembershipTypes.Add(membershipType);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Errors = new List<string> { $"Erreur lors de la création: {ex.Message}" };
                return View(membershipType);
            }
        }
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();
            var membershipType = await _context.MembershipTypes.FindAsync(id);
            if (membershipType == null)
                return NotFound();
            return View(membershipType);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MembershipType membershipType)
        {
            if (id != membershipType.Id)
                return NotFound();
            if (!ModelState.IsValid)
            {
                ViewBag.Errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                return View(membershipType);
            }
            try
            {
                _context.Update(membershipType);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Errors = new List<string> { $"Erreur lors de la modification: {ex.Message}" };
                return View(membershipType);
            }
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();
            var membershipType = await _context.MembershipTypes.FindAsync(id);
            if (membershipType == null)
                return NotFound();
            return View(membershipType);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var membershipType = await _context.MembershipTypes.FindAsync(id);
                if (membershipType != null)
                {
                    _context.MembershipTypes.Remove(membershipType);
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
