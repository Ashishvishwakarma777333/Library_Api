using System.ComponentModel.DataAnnotations;

namespace Library_Api.Dtos
{
    public class ReturnDto
    {
        [Required]
        public int BorrowId { get; set; }
    }
}

