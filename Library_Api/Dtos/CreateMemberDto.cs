using System.ComponentModel.DataAnnotations;

namespace Library_Api.Dtos
{
    public class CreateMemberDto
    {
        [Required]
        public string Name { get; set; }


        [Required, EmailAddress]
        public string Email { get; set; }


        public string Phone { get; set; }
    }
}
