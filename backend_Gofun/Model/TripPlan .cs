using System.ComponentModel.DataAnnotations.Schema;

namespace backend_Gofun.Model
{
    public class TripPlan
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string Mood { get; set; }
        public long DaysCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public long Budget { get; set; }


        [ForeignKey("User")]
        public long? UserId { get; set; }
        public User? User { get; set; }

    }
}
