using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArtsyHubAPI.Models
{
    [Table("bookings")]
    public class Booking
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int NoOfTickets { get; set; }
        [Required]
        public Users User { get; set; }
        [ForeignKey(nameof(User))]
        public int UserId { get; set; }
        [Required]
        public bool IsConfirmed { get; set; }
        [Required]
        public bool IsDeleted { get; set; }
        [Required]
        public Exibition Exibition { get; set; }
        [ForeignKey(nameof(Exibition))]
        public int ExibitionId { get; set; }
    }
}
