using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShawnBookshop.Models
{
    public class Sale
    {
        public int Id { get; set; }

        [Display(Name = "Receipt No.")]
        public string ReceiptNumber { get; set; } = "SB-" + Guid.NewGuid().ToString("N")[..8].ToUpper();

        public int? CustomerId { get; set; }
        public Customer? Customer { get; set; }

        [Display(Name = "Cashier")]
        [StringLength(150)]
        public string CashierName { get; set; } = "Admin";

        public DateTime SaleDate { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(10,2)")]
        public decimal SubTotal { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Discount")]
        public decimal Discount { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "VAT (16%)")]
        public decimal Tax { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Grand Total")]
        public decimal Total { get; set; }

        [StringLength(30)]
        [Display(Name = "Payment Method")]
        public string PaymentMethod { get; set; } = "Cash";

        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Amount Paid")]
        public decimal AmountPaid { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Change")]
        public decimal Change { get; set; }

        public ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
    }

    public class SaleItem
    {
        public int Id { get; set; }

        public int SaleId { get; set; }
        public Sale? Sale { get; set; }

        public int BookId { get; set; }
        public Book? Book { get; set; }

        [StringLength(200)]
        public string BookTitleSnapshot { get; set; } = string.Empty;

        [Column(TypeName = "decimal(10,2)")]
        public decimal UnitPrice { get; set; }

        [Range(1, 10000)]
        public int Quantity { get; set; }

        [NotMapped]
        public decimal LineTotal => UnitPrice * Quantity;
    }
}
