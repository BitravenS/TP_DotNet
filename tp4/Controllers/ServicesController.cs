using Microsoft.AspNetCore.Mvc;
using AssetStore.Services;
using System.Threading.Tasks;
namespace AssetStore.Controllers
{
    public class ServicesController : Controller
    {
        private readonly IItemService _movieService;
        public ServicesController(IItemService movieService)
        {
            _movieService = movieService;
        }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> ActionItemsWithStock()
        {
            var movies = await _movieService.GetActionItemsWithStockAsync();
            ViewBag.Title = "Films Action avec Stock > 0";
            ViewBag.Description = "Affiche les films de genre Action avec un stock disponible";
            return View("ServiceResult", movies);
        }
        public async Task<IActionResult> ItemsSorted()
        {
            var movies = await _movieService.GetItemsSortedByReleaseDateAndTitleAsync();
            ViewBag.Title = "Films Triés par Date de Sortie et Titre";
            ViewBag.Description = "Affiche tous les films ordonnés par date de sortie, puis par titre";
            return View("ServiceResult", movies);
        }
        public async Task<IActionResult> TotalItemCount()
        {
            var count = await _movieService.GetTotalItemCountAsync();
            ViewBag.Title = "Nombre Total de Films";
            ViewBag.Description = "Compte le nombre total de films dans la base de données";
            ViewBag.Count = count;
            return View("TotalCount");
        }
        public async Task<IActionResult> SubscribedMembersHighDiscount()
        {
            var customers = await _movieService.GetSubscribedMembersWithHighDiscountAsync();
            ViewBag.Title = "Clients Abonnés à la Newsletter avec Réduction > 10%";
            ViewBag.Description = "Affiche les clients abonnés à la newsletter avec un taux de réduction supérieur à 10%";
            return View("MemberResult", customers);
        }
        public async Task<IActionResult> ItemsWithGenres()
        {
            var moviesGenres = await _movieService.GetItemsWithGenresAsync();
            ViewBag.Title = "Films avec leurs Genres";
            ViewBag.Description = "Affiche la liste des films avec leur genre au format 'Titre - Genre'";
            return View("ItemsGenreResult", moviesGenres);
        }
        public async Task<IActionResult> Top3GenresWithMostItems()
        {
            var genreCounts = await _movieService.GetTop3GenresWithMostItemsAsync();
            ViewBag.Title = "Top 3 Genres avec le Plus de Films";
            ViewBag.Description = "Affiche les 3 genres ayant le plus grand nombre de films";
            return View("GenreCountResult", genreCounts);
        }
    }
}
