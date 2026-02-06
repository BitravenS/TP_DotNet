using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TP2.Models;
using TP2.Services;
namespace TP2.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ICustomerService _customerService;
        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }
        public async Task<IActionResult> Index(string? name, bool? isSubscribed, int? membershipTypeId)
        {
            var customers = await _customerService.GetCustomersWithMembershipAsync();
            if (!string.IsNullOrWhiteSpace(name))
            {
                customers = customers.Where(c => c.Name != null && c.Name.Contains(name));
            }
            if (isSubscribed.HasValue)
            {
                customers = customers.Where(c => c.IsSubscribed == isSubscribed.Value);
            }
            if (membershipTypeId.HasValue && membershipTypeId.Value > 0)
            {
                customers = customers.Where(c => c.MembershipTypeId == membershipTypeId.Value);
            }
            var membershipTypes = await _customerService.GetAllMembershipTypesAsync();
            ViewBag.MembershipTypes = new SelectList(membershipTypes, "Id", "DiscountRate", membershipTypeId);
            ViewBag.FilterName = name;
            ViewBag.FilterIsSubscribed = isSubscribed;
            return View(customers);
        }
        public async Task<IActionResult> Create()
        {
            var membershipTypes = await _customerService.GetAllMembershipTypesAsync();
            ViewBag.MembershipTypes = new SelectList(membershipTypes, "Id", "DiscountRate");
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Customer customer)
        {
            if (ModelState.IsValid)
            {
                await _customerService.CreateCustomerAsync(customer);
                return RedirectToAction(nameof(Index));
            }
            var membershipTypes = await _customerService.GetAllMembershipTypesAsync();
            ViewBag.MembershipTypes = new SelectList(membershipTypes, "Id", "DiscountRate", customer.MembershipTypeId);
            return View(customer);
        }
        public async Task<IActionResult> Details(int id)
        {
            var customer = await _customerService.GetCustomerByIdAsync(id);
            if (customer == null) return NotFound();
            return View(customer);
        }
        public async Task<IActionResult> Edit(int id)
        {
            var customer = await _customerService.GetCustomerByIdAsync(id);
            if (customer == null) return NotFound();
            var membershipTypes = await _customerService.GetAllMembershipTypesAsync();
            ViewBag.MembershipTypes = new SelectList(membershipTypes, "Id", "DiscountRate", customer.MembershipTypeId);
            return View(customer);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Customer customer)
        {
            if (!ModelState.IsValid)
            {
                var membershipTypes = await _customerService.GetAllMembershipTypesAsync();
                ViewBag.MembershipTypes = new SelectList(membershipTypes, "Id", "DiscountRate", customer.MembershipTypeId);
                return View(customer);
            }
            await _customerService.UpdateCustomerAsync(customer);
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _customerService.GetCustomerByIdAsync(id);
            if (customer == null) return NotFound();
            return View(customer);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _customerService.DeleteCustomerAsync(id);
            if (!result) return NotFound();
            return RedirectToAction(nameof(Index));
        }
    }
}