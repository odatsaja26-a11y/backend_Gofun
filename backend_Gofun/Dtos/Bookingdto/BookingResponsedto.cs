namespace backend_Gofun.Dtos.Bookingdto
{
    public class BookingResponsedto
    {
        public long Id { get; set; }
        public DateTime Date { get; set; }
        public long GuestsCount { get; set; }
        public long TotalPrice { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? SpecialNotes { get; set; }
    }
}
