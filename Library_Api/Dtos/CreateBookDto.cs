using System.ComponentModel.DataAnnotations;

namespace Library_Api.Dtos
{
    public class CreateBookDto
    {
        [Required]
        public string Title { get; set; }
        [Required]
        public string Author { get; set; }
        [Required]
        public string ISBN { get; set; }
        public int? PublishedYear { get; set; }
        [Range(0, int.MaxValue)]
        public int AvailableCopies { get; set; }
    }
}
