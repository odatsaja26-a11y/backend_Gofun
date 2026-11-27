namespace backend_Gofun.Dtos.Experiencedto
{
    public class ExperienceResponsedto
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public string City { get; set; }
        public long Price { get; set; }
        //public long DurationHours { get; set; }
        public string MoodTag { get; set; }
        public double RatingAverage { get; set; }
        public long ReviewsCount { get; set; }
    }
}
