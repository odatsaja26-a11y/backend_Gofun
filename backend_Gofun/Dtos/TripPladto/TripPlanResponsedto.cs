namespace backend_Gofun.Dtos.TripPladto
{
    public class TripPlanResponsedto
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string Mood { get; set; }
        public long DaysCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public long Budget { get; set; }
    }
}
