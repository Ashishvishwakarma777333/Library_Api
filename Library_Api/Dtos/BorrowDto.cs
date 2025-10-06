using System.ComponentModel.DataAnnotations;

namespace Library_Api.Dtos
{
    public class BorrowDto
    {
        [Required]
        public int MemberId { get; set; }


        [Required]
        public int BookId { get; set; }
    }
}
