using AssetStore.Models;
using System.Collections.Generic;
namespace AssetStore.Models.ViewModels
{
    public class ItemListViewModel
    {
        public List<Item> Items { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public string SortBy { get; set; }
        public string SortOrder { get; set; }
        public string SearchString { get; set; }
    }
}
