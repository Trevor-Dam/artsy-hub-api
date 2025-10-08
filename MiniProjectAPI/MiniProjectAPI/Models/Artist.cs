using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArtsyHubAPI.Models
{
    [Table("artists")]
    public class Artist
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;
        [Required]
        [StringLength(150)]
        public string Surname { get; set; } = string.Empty ;
        [Required]
        public string Bio { get; set; } = string.Empty;
        [Required]
        public int Age { get; set; }
        [Required]
        public char Race {  get; set; }
        [Required]
        public char Gender { get; set; }
        [Required]
        public string Style { get; set; } = string.Empty ;
    }
}
