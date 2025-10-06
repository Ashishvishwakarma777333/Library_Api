using System.ComponentModel.DataAnnotations;

namespace Library_Api.Models
{
    public class Member
    {
        public int MemberId { get; set; }


        [Required, MaxLength(200)]
        public string Name { get; set; }


        [Required, EmailAddress]
        public string Email { get; set; }


        public string? Phone { get; set; }


        public DateTime JoinDate { get; set; } = DateTime.UtcNow;
        public string? PasswordHash { get; internal set; }
    }
}
