using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SecureCore.Models;
using SecureCore.Data;
using Microsoft.EntityFrameworkCore;
namespace SecureCore.Controllers;
[Authorize]
public class AccountController : Controller
{
    private readonly UserManager<CoreUser> _userManager;
    private readonly ApplicationDbContext _context;
    public AccountController(UserManager<CoreUser> userManager, ApplicationDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }
    [HttpGet]
    [Authorize(Roles = "Admin")] 
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await _userManager.Users.ToListAsync();
        return View(users);
    }
    [HttpGet]
    public async Task<IActionResult> GetUserCart()
    {
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }
        var cartItems = await _context.PanierParUsers
            .Where(p => p.UserId == userId)
            .Include(p => p.Produit)
            .ToListAsync();
        return View(cartItems);
    }
    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return NotFound();
        }
        return View(user);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateProfile(CoreUser model)
    {
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return NotFound();
        }
        user.City = model.City;
        user.PhoneNumber = model.PhoneNumber;
        var result = await _userManager.UpdateAsync(user);
        if (result.Succeeded)
        {
            return RedirectToAction(nameof(Profile));
        }
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }
        return View(nameof(Profile), user);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddToCart(int produitId, int quantity = 1)
    {
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }
        var produit = await _context.Produits.FindAsync(produitId);
        if (produit == null)
        {
            return NotFound("Product not found");
        }
        var cartItem = await _context.PanierParUsers
            .FirstOrDefaultAsync(p => p.UserId == userId && p.ProduitId == produitId);
        if (cartItem != null)
        {
            cartItem.Quantity += quantity;
        }
        else
        {
            cartItem = new PanierParUser
            {
                UserId = userId,
                ProduitId = produitId,
                Quantity = quantity
            };
            _context.PanierParUsers.Add(cartItem);
        }
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(GetUserCart));
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveFromCart(int cartItemId)
    {
        var cartItem = await _context.PanierParUsers.FindAsync(cartItemId);
        if (cartItem == null)
        {
            return NotFound();
        }
        var userId = _userManager.GetUserId(User);
        if (cartItem.UserId != userId)
        {
            return Unauthorized();
        }
        _context.PanierParUsers.Remove(cartItem);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(GetUserCart));
    }
}
