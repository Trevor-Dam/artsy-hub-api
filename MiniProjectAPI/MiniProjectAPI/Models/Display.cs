using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArtsyHubAPI.Models
{
    [Table("displays")]
    [PrimaryKey(nameof(ArtPieceID), nameof(ExibitionID))]
    public class Display
    {
        [Required]
        public ArtPiece Piece { get; set; }
        [ForeignKey(nameof(Piece))]
        public int ArtPieceID { get; set; }
        [Required]
        public Exibition Exibition { get; set; }
        [ForeignKey(nameof(Exibition))]
        public int ExibitionID { get; set; }
        [Required]
        public string Status { get; set; } = string.Empty;
        [Required]
        public bool IsSetup { get; set; }
        public bool IsRemoved { get; set; }
    }
}
