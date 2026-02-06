using System.ComponentModel.DataAnnotations.Schema;
namespace TP2.Models
{
    public class PanierParUser
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int ProductId { get; set; }
        [ForeignKey("ProductId")]
        public Product? Product { get; set; }
    }
}