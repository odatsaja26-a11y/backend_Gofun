using System.ComponentModel.DataAnnotations.Schema;

namespace backend_Gofun.Model
{
    public class Destination
    {
        public long Id { get; set; }
        public long DayNumber { get; set; }
        public long OrderIndex { get; set; }
        public string CustomActivityTitle { get; set; }

        public string? Notes { get; set; }
        [ForeignKey("TripPlan")]
        public long TripPlanId { get; set; }
        public TripPlan TripPlan { get; set; }
        [ForeignKey("Experience")]
        public long? ExperienceId { get; set; }
        public Experience? Experience { get; set; }
    }
}
