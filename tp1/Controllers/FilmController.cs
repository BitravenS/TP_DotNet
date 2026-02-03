using Microsoft.AspNetCore.Mvc;
using tp1.Models;
using tp1.ViewModels;

namespace tp1.Controllers;

public class FilmController : Controller
{
    private readonly List<Film> _catalogue = new()
    {
        new Film { Id = 1, Titre = "Inception" },
        new Film { Id = 2, Titre = "Interstellar" },
        new Film { Id = 3, Titre = "The Dark Knight" },
    };

    public IActionResult Index() => View(_catalogue);

    public IActionResult Modifier(int id) => Content("Id reçu : " + id);

    [Route("Film/sortie/{year:int}/{month:int}")]
    public IActionResult ByRelease(int year, int month) =>
        Content($"Films sortis en {month}/{year}");

    public IActionResult FilmsUtilisateur(int id)
    {
        var utilisateur = new Utilisateur { Id = id, Nom = "Karim" };
        var films = new List<Film>
        {
            new Film { Id = 1, Titre = "Matrix" },
            new Film { Id = 2, Titre = "Avatar" },
            new Film { Id = 3, Titre = "Gladiator" },
        };

        var vm = new FilmUtilisateurViewModel
        {
            Utilisateur = utilisateur,
            Films = films,
        };

        return View(vm);
    }

    public IActionResult Details(int id) =>
        View(new Film { Id = id, Titre = "Film " + id });
}
