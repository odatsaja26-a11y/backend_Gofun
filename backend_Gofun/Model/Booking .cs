using System.ComponentModel.DataAnnotations.Schema;

namespace backend_Gofun.Model
{
    public class Booking
    {
        public long Id { get; set; }
        public DateTime Date { get; set; }
        public long GuestsCount { get; set; }
        public long TotalPrice { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? SpecialNotes { get; set; }

        [ForeignKey("User")]
        public long? UserId { get; set; }
        public User? User { get; set; }


        [ForeignKey("Experience")]
        public long? ExperienceId { get; set; }
        public Experience? Experience { get; set; }
    }
}
