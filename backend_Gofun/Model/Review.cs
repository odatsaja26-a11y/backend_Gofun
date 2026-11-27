using System.ComponentModel.DataAnnotations.Schema;

namespace backend_Gofun.Model
{
    public class Review
    {
        public long Id { get; set; }
        public long Rating { get; set; }
        public string Comment { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsFeatured { get; set; }

        [ForeignKey("User")]
        public long? UserId { get; set; }
        public User? User { get; set; }

        [ForeignKey("Experience")]
        public long? ExperienceId { get; set; }
        public Experience? Experience { get; set; }

    }

}

