using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArtsyHubAPI.Models
{
    [Table("eligibility")]
    public class Eligibility
    {
        [Key]
        public int Id { get; set; }
        public char IncludedRace { get; set; } = '\0';
        public char ExcludedRace { get; set; } = '\0';
        public char IncludedGender { get; set; } = '\0';
        public char ExcludedGender { get; set; } = '\0';
        public int MinimumAge { get; set; } = 0;
        public int MaximumAge { get; set; } = 0;
        
    }
}
