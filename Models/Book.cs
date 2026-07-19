using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShawnBookshop.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required, StringLength(200)]
        [Display(Name = "Title")]
        public string Title { get; set; } = string.Empty;

        [StringLength(20)]
        [Display(Name = "ISBN")]
        public string? Isbn { get; set; }

        [Required]
        [Display(Name = "Author")]
        public int AuthorId { get; set; }
        public Author? Author { get; set; }

        [Required]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        [Range(0, 999999)]
        [Display(Name = "Unit Price (KES)")]
        public decimal Price { get; set; }

        [Required]
        [Range(0, 100000)]
        [Display(Name = "Stock Quantity")]
        public int StockQuantity { get; set; }

        [Range(0, 100000)]
        [Display(Name = "Reorder Level")]
        public int ReorderLevel { get; set; } = 5;

        [StringLength(300)]
        public string? CoverImageUrl { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        public DateTime DateAdded { get; set; } = DateTime.Now;

        [NotMapped]
        public bool LowStock => StockQuantity <= ReorderLevel;
    }
}
