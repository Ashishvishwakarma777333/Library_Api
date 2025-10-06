using System.ComponentModel.DataAnnotations;

namespace Library_Api.Dtos
{
    public class RegisterDto
    {
        [Required]
        public string Name { get; set; }


        [Required, EmailAddress]
        public string Email { get; set; }


        [Required, MinLength(6)]
        public string Password { get; set; }
        [Required, MinLength(10)]
        public string Phone { get; set; }
    }
}
