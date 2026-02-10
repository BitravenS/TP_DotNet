using System.Collections.Generic;
using System.Linq;
namespace CineManager.Models.ViewModels
{
    public class ClientListViewModel
    {
        public List<Client> Clients { get; set; } = new();
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public string? SearchString { get; set; }
    }
}
