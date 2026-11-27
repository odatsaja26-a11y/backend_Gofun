using System.ComponentModel.DataAnnotations;

namespace backend_Gofun.Model
{
    public class User
    {

        public long Id { get; set; }
        [MaxLength(50)]
        public string Username { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        public string PasswordHash { get; set; }

        public DateTime CreatedAt { get; set; }
        public bool IsAdmin { get; set; }

        public long BirthDay { get; set; }

        public long BirthMonth { get; set; }

        public long BirthYear { get; set; }
    }
}
