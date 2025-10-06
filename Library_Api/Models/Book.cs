using System.ComponentModel.DataAnnotations;

namespace Library_Api.Models
{
    public class Book
    {
        public int BookId { get; set; }


        [Required, MaxLength(250)]
        public string Title { get; set; }


        [Required, MaxLength(200)]
        public string Author { get; set; }


        [Required, MaxLength(20)]
        public string ISBN { get; set; }


        public int? PublishedYear { get; set; }


        [Range(0, int.MaxValue)]
        public int AvailableCopies { get; set; }
    }
}
