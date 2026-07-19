namespace ShawnBookshop.Models
{
    public class CartItem
    {
        public int BookId { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public int AvailableStock { get; set; }
        public decimal LineTotal => UnitPrice * Quantity;
    }

    public class CheckoutViewModel
    {
        public int? CustomerId { get; set; }
        public string PaymentMethod { get; set; } = "Cash";
        public decimal Discount { get; set; }
        public decimal AmountPaid { get; set; }
        public string CashierName { get; set; } = "Admin";
    }
}
