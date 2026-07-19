namespace ShawnBookshop.Models
{
    public class ShopSettings
    {
        public string ShopName { get; set; } = "Shawn Bookshop";
        public string Slogan { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string TaxPin { get; set; } = string.Empty;
        public string LogoPath { get; set; } = "/images/logo.svg";
    }
}
