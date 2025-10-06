using System.ComponentModel.DataAnnotations;

namespace Library_Api.Dtos
{
    public class LoginDto
    {
        [Required, EmailAddress]
        public string Email { get; set; }


        [Required]
        public string Password { get; set; }
    }
}
