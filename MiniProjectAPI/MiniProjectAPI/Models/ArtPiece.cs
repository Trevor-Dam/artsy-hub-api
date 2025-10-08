using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArtsyHubAPI.Models
{
    [Table("artpieces")]
    public class ArtPiece
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string ArtFile { get; set; } = string.Empty;
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string Description { get; set; } = string.Empty;
        [Required]
        [Precision(20,2)]
        public decimal Value { get; set; }
        [Required]
        public string Type { get; set; } = string.Empty ;
        [Required]
        public bool IsAvailable { get; set; }
        public Artist Artists { get; set; }
        [Required]
        [ForeignKey(nameof(Artists))]
        public int ArtistsId { get; set; }
    }
}
