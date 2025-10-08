using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArtsyHubAPI.Models
{
    [Table("guests")]
    public class Guest
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Surname { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public Users Users { get; set; }
        [Required]
        [ForeignKey(nameof(Users))]
        public int UserId { get; set; }
        [Required]
        public Booking Bookings { get; set; }
        [Required]
        [ForeignKey(nameof(Bookings))]
        public int BookingId { get; set; }
        [Required]
        public bool HasAttended { get; set; }
    }
}
