using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShawnBookshop.Data;
using ShawnBookshop.Models;

namespace ShawnBookshop.Controllers
{
    [Authorize]
    public class SalesController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private const string CartKey = "ShawnBookshop_Cart";

        public SalesController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Sales  (Sales history)
        public async Task<IActionResult> Index(DateTime? from, DateTime? to)
        {
            var query = _context.Sales.Include(s => s.Customer).AsQueryable();
            if (from.HasValue) query = query.Where(s => s.SaleDate.Date >= from.Value.Date);
            if (to.HasValue) query = query.Where(s => s.SaleDate.Date <= to.Value.Date);

            ViewBag.From = from?.ToString("yyyy-MM-dd");
            ViewBag.To = to?.ToString("yyyy-MM-dd");
            // SQLite's EF Core provider can't translate SUM() over decimal columns server-side.
            ViewBag.TotalRevenue = (await query.Select(s => s.Total).ToListAsync()).Sum();

            return View(await query.OrderByDescending(s => s.SaleDate).ToListAsync());
        }

        // GET: Sales/Pos  -- the point-of-sale screen
        public async Task<IActionResult> Pos(string? search)
        {
            var books = _context.Books.Include(b => b.Author).Where(b => b.StockQuantity > 0).AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
                books = books.Where(b => b.Title.Contains(search) || (b.Isbn != null && b.Isbn.Contains(search)));

            ViewBag.Books = await books.OrderBy(b => b.Title).Take(50).ToListAsync();
            ViewBag.Customers = await _context.Customers.OrderBy(c => c.FullName).ToListAsync();
            ViewBag.Cart = GetCart();
            ViewBag.Search = search;
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int bookId, int quantity = 1)
        {
            var book = await _context.Books.FindAsync(bookId);
            if (book is null) return NotFound();

            var cart = GetCart();
            var existing = cart.FirstOrDefault(c => c.BookId == bookId);
            int desiredQty = (existing?.Quantity ?? 0) + quantity;

            if (desiredQty > book.StockQuantity)
            {
                TempData["Error"] = $"Only {book.StockQuantity} unit(s) of '{book.Title}' left in stock.";
                return RedirectToAction(nameof(Pos));
            }

            if (existing is not null)
            {
                existing.Quantity = desiredQty;
            }
            else
            {
                cart.Add(new CartItem
                {
                    BookId = book.Id,
                    Title = book.Title,
                    UnitPrice = book.Price,
                    Quantity = quantity,
                    AvailableStock = book.StockQuantity
                });
            }

            SaveCart(cart);
            return RedirectToAction(nameof(Pos));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult RemoveFromCart(int bookId)
        {
            var cart = GetCart();
            cart.RemoveAll(c => c.BookId == bookId);
            SaveCart(cart);
            return RedirectToAction(nameof(Pos));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult ClearCart()
        {
            HttpContext.Session.Remove(CartKey);
            return RedirectToAction(nameof(Pos));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            var cart = GetCart();
            if (!cart.Any())
            {
                TempData["Error"] = "Cart is empty. Add at least one book before checking out.";
                return RedirectToAction(nameof(Pos));
            }

            // Re-validate stock at checkout time to avoid over-selling
            foreach (var item in cart)
            {
                var book = await _context.Books.FindAsync(item.BookId);
                if (book is null || book.StockQuantity < item.Quantity)
                {
                    TempData["Error"] = $"Insufficient stock for '{item.Title}'. Please adjust the cart.";
                    return RedirectToAction(nameof(Pos));
                }
            }

            var subTotal = cart.Sum(c => c.LineTotal);
            var discount = model.Discount < 0 ? 0 : model.Discount;
            var taxable = Math.Max(0, subTotal - discount);
            var tax = Math.Round(taxable * 0.16m, 2); // 16% VAT (Kenya standard rate)
            var total = taxable + tax;

            var currentUser = await _userManager.GetUserAsync(User);
            var cashierName = currentUser?.FullName ?? User.Identity?.Name ?? "Admin";

            var sale = new Sale
            {
                CustomerId = model.CustomerId,
                CashierName = cashierName,
                SaleDate = DateTime.Now,
                SubTotal = subTotal,
                Discount = discount,
                Tax = tax,
                Total = total,
                PaymentMethod = model.PaymentMethod,
                AmountPaid = model.AmountPaid < total ? total : model.AmountPaid,
                Change = model.AmountPaid > total ? model.AmountPaid - total : 0
            };

            foreach (var item in cart)
            {
                sale.SaleItems.Add(new SaleItem
                {
                    BookId = item.BookId,
                    BookTitleSnapshot = item.Title,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity
                });

                var book = await _context.Books.FindAsync(item.BookId);
                if (book is not null) book.StockQuantity -= item.Quantity;
            }

            _context.Sales.Add(sale);
            await _context.SaveChangesAsync();

            HttpContext.Session.Remove(CartKey);
            TempData["Success"] = "Sale completed successfully!";
            return RedirectToAction(nameof(Receipt), new { id = sale.Id });
        }

        // GET: Sales/Receipt/5  -- printable receipt with shop logo & name
        public async Task<IActionResult> Receipt(int id)
        {
            var sale = await _context.Sales
                .Include(s => s.Customer)
                .Include(s => s.SaleItems)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (sale is null) return NotFound();
            return View(sale);
        }

        public async Task<IActionResult> Details(int id)
        {
            var sale = await _context.Sales
                .Include(s => s.Customer)
                .Include(s => s.SaleItems).ThenInclude(si => si.Book)
                .FirstOrDefaultAsync(s => s.Id == id);
            if (sale is null) return NotFound();
            return View(sale);
        }

        private List<CartItem> GetCart() => HttpContext.Session.GetObject<List<CartItem>>(CartKey) ?? new List<CartItem>();
        private void SaveCart(List<CartItem> cart) => HttpContext.Session.SetObject(CartKey, cart);
    }
}
