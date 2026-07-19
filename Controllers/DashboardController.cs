using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShawnBookshop.Data;

namespace ShawnBookshop.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;
        public DashboardController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var today = DateTime.Today;

            ViewBag.TotalBooks = await _context.Books.CountAsync();
            ViewBag.TotalStock = await _context.Books.SumAsync(b => (int?)b.StockQuantity) ?? 0;
            ViewBag.TotalCustomers = await _context.Customers.CountAsync();
            ViewBag.LowStockCount = await _context.Books.CountAsync(b => b.StockQuantity <= b.ReorderLevel);

            // Note: SQLite's EF Core provider can't translate SUM() over decimal columns server-side,
            // so we pull the (small) result set client-side and sum in memory.
            ViewBag.TodaySales = (await _context.Sales
                .Where(s => s.SaleDate.Date == today)
                .Select(s => s.Total)
                .ToListAsync()).Sum();

            ViewBag.TodayTransactions = await _context.Sales.CountAsync(s => s.SaleDate.Date == today);

            ViewBag.MonthSales = (await _context.Sales
                .Where(s => s.SaleDate.Month == today.Month && s.SaleDate.Year == today.Year)
                .Select(s => s.Total)
                .ToListAsync()).Sum();

            ViewBag.RecentSales = await _context.Sales
                .Include(s => s.Customer)
                .OrderByDescending(s => s.SaleDate)
                .Take(8)
                .ToListAsync();

            ViewBag.LowStockBooks = await _context.Books
                .Where(b => b.StockQuantity <= b.ReorderLevel)
                .Include(b => b.Author)
                .Take(6)
                .ToListAsync();

            return View();
        }
    }
}
