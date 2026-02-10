using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
namespace CineManager.Models.ViewModels
{
    public class FilmVM
    {
        public Film Film { get; set; } = new Film();
        [Display(Name = "Photo")]
        public IFormFile? Photo { get; set; }
    }
}