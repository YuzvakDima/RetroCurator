using System.ComponentModel.DataAnnotations;

namespace RetroCurator.Models
{
    public class Game
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string RomPath { get; set; }

        public string? Platform { get; set; }

        public string? FileHash { get; set; } 

        public string? CoverImagePath { get; set; } 
        public int? ReleaseYear { get; set; }
        public string? Description { get; set; }
    }
}