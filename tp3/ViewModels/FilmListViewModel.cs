using CineManager.Models;
using System.Collections.Generic;
namespace CineManager.Models.ViewModels
{
    public class FilmListViewModel
    {
        public List<Film> Films { get; set; } = new();
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public string? SortBy { get; set; }
        public string? SortOrder { get; set; }
        public string? SearchString { get; set; }
    }
}
