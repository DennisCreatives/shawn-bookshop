using System.ComponentModel.DataAnnotations;

namespace ShawnBookshop.Models
{
    public class Author
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Nationality { get; set; }

        [StringLength(500)]
        public string? Bio { get; set; }

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
