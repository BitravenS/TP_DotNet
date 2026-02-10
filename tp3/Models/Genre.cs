using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace CineManager.Models
{
    public class Genre
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Le nom du genre est requis")]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;
        [StringLength(500)]
        public string? Description { get; set; }
        public virtual ICollection<Film>? Films { get; set; }
    }
}
