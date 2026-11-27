namespace backend_Gofun.Dtos.Reviewdto
{
    public class ReviewResponsedto
    {
        public long Id { get; set; }
        public long Rating { get; set; }
        public string Comment { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsFeatured { get; set; }
    }
}
