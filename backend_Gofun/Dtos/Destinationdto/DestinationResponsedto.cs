namespace backend_Gofun.Dtos.Destinationdto
{
    public class DestinationResponsedto
    {
        public long Id { get; set; }
        public long DayNumber { get; set; }
        public long OrderIndex { get; set; }
        public string CustomActivityTitle { get; set; }

        public string? Notes { get; set; }
    }
}
