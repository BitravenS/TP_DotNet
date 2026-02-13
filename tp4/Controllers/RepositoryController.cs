using Microsoft.AspNetCore.Mvc;
using AssetStore.Repositories;
using System.Threading.Tasks;
namespace AssetStore.Controllers
{
    public class RepositoryController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        public RepositoryController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IActionResult> Index()
        {
            ViewBag.TotalItems = await _unitOfWork.Items.CountAsync();
            ViewBag.TotalMembers = await _unitOfWork.Members.CountAsync();
            ViewBag.TotalGenres = await _unitOfWork.Genres.CountAsync();
            ViewBag.TotalMembershipTypes = await _unitOfWork.MembershipTypes.CountAsync();
            return View();
        }
        public async Task<IActionResult> Items()
        {
            var movies = await _unitOfWork.Items.GetAllItemsWithGenreAsync();
            return View(movies);
        }
        public async Task<IActionResult> Members()
        {
            var customers = await _unitOfWork.Members.GetAllMembersWithMembershipAsync();
            return View(customers);
        }
        public async Task<IActionResult> Genres()
        {
            var genres = await _unitOfWork.Genres.GetAllGenresWithItemsAsync();
            return View(genres);
        }
        public async Task<IActionResult> TopGenres()
        {
            var topGenres = await _unitOfWork.Genres.GetTopGenresWithMostItemsAsync(3);
            return View(topGenres);
        }
        public async Task<IActionResult> ItemsWithStock()
        {
            var movies = await _unitOfWork.Items.GetItemsWithStockAsync();
            return View(movies);
        }
        public async Task<IActionResult> NewsletterSubscribers()
        {
            var customers = await _unitOfWork.Members.GetNewsletterSubscribersAsync();
            return View(customers);
        }
        public async Task<IActionResult> HighDiscountMembers()
        {
            var customers = await _unitOfWork.Members.GetMembersWithHighDiscountAsync();
            return View(customers);
        }
        public async Task<IActionResult> SearchItems(string searchTerm)
        {
            ViewBag.SearchTerm = searchTerm;
            if (string.IsNullOrEmpty(searchTerm))
            {
                return View(new System.Collections.Generic.List<Models.Item>());
            }
            var movies = await _unitOfWork.Items.SearchItemsAsync(searchTerm);
            return View(movies);
        }
        public async Task<IActionResult> SearchMembers(string searchTerm)
        {
            ViewBag.SearchTerm = searchTerm;
            if (string.IsNullOrEmpty(searchTerm))
            {
                return View(new System.Collections.Generic.List<Models.Member>());
            }
            var customers = await _unitOfWork.Members.SearchMembersAsync(searchTerm);
            return View(customers);
        }
    }
}
