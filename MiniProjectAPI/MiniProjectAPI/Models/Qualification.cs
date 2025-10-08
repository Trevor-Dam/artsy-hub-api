using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArtsyHubAPI.Models
{
    [Table("qualifications")]
    [PrimaryKey(nameof(EligibilityId), nameof(ExibitionId))]
    public class Qualification
    {
        [Required]
        public Eligibility Eligibility { get; set; }
        [ForeignKey(nameof(Eligibility))]
        public int EligibilityId { get; set; }
        [Required]
        public Exibition Exibition { get; set; }
        [ForeignKey(nameof(Exibition))]
        public int ExibitionId { get; set; }

    }
}
