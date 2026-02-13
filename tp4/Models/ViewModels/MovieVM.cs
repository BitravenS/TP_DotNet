using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
namespace AssetStore.Models.ViewModels
{
    public class ItemVM
    {
        public Item Item { get; set; } = new Item();
        [Display(Name = "Photo")]
        public IFormFile? Photo { get; set; }
    }
}