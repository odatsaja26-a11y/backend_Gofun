using System.ComponentModel.DataAnnotations;

namespace backend_Gofun.Model
{
    public class Lookup
    {
        public long Id { get; set; }
        public int MajorCode { get; set; }
        public int MinorCode { get; set; }
        [MaxLength(50)]
        public string Name { get; set; }
    }
}
