using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace CineManager.Models
{
    public class Film
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Le titre est requis")]
        [StringLength(100, ErrorMessage = "Le titre ne peut pas dépasser 100 caractères")]
        public string Title { get; set; } = string.Empty;
        [StringLength(1000)]
        public string? Description { get; set; }
        [Display(Name = "Affiche")]
        public string? ImageFile { get; set; }
        [Required(ErrorMessage = "La date de sortie est requise")]
        [Display(Name = "Date de Sortie")]
        [DataType(DataType.Date)]
        public DateTime ReleaseDate { get; set; }
        [Range(1, 1000, ErrorMessage = "La durée doit être entre 1 et 1000 minutes")]
        [Display(Name = "Durée (min)")]
        public int Duration { get; set; }
        [Range(0, 10, ErrorMessage = "La note doit être entre 0 et 10")]
        public double Rating { get; set; }
        [Required(ErrorMessage = "Le genre est requis")]
        public int GenreId { get; set; }
        [ForeignKey("GenreId")]
        public virtual Genre? Genre { get; set; }
        public DateTime DateAjoutFilm { get; set; } = DateTime.Now;
    }
}
