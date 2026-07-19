using System.ComponentModel.DataAnnotations;

namespace ShawnBookshop.Models
{
    public class Customer
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [StringLength(20)]
        [Display(Name = "Phone Number")]
        public string? Phone { get; set; }

        [StringLength(150), EmailAddress]
        public string? Email { get; set; }

        [StringLength(250)]
        public string? Address { get; set; }

        public DateTime DateRegistered { get; set; } = DateTime.Now;

        public ICollection<Sale> Sales { get; set; } = new List<Sale>();
    }
}
