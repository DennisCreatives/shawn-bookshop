using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ShawnBookshop.Data;
using ShawnBookshop.Models;

namespace ShawnBookshop.Controllers
{
    [Authorize]
    public class BooksController : Controller
    {
        private readonly AppDbContext _context;
        public BooksController(AppDbContext context) => _context = context;

        // GET: Books
        public async Task<IActionResult> Index(string? search, int? categoryId)
        {
            var query = _context.Books.Include(b => b.Author).Include(b => b.Category).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(b => b.Title.Contains(search) || (b.Isbn != null && b.Isbn.Contains(search)));

            if (categoryId.HasValue)
                query = query.Where(b => b.CategoryId == categoryId);

            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", categoryId);
            ViewBag.Search = search;

            return View(await query.OrderBy(b => b.Title).ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id is null) return NotFound();
            var book = await _context.Books.Include(b => b.Author).Include(b => b.Category)
                .FirstOrDefaultAsync(b => b.Id == id);
            if (book is null) return NotFound();
            return View(book);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateDropdowns();
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,Isbn,AuthorId,CategoryId,Price,StockQuantity,ReorderLevel,CoverImageUrl,Description")] Book book)
        {
            if (ModelState.IsValid)
            {
                book.DateAdded = DateTime.Now;
                _context.Add(book);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"'{book.Title}' was added successfully.";
                return RedirectToAction(nameof(Index));
            }
            await PopulateDropdowns(book.AuthorId, book.CategoryId);
            return View(book);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null) return NotFound();
            var book = await _context.Books.FindAsync(id);
            if (book is null) return NotFound();
            await PopulateDropdowns(book.AuthorId, book.CategoryId);
            return View(book);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Isbn,AuthorId,CategoryId,Price,StockQuantity,ReorderLevel,CoverImageUrl,Description,DateAdded")] Book book)
        {
            if (id != book.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(book);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = $"'{book.Title}' was updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Books.Any(e => e.Id == book.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            await PopulateDropdowns(book.AuthorId, book.CategoryId);
            return View(book);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null) return NotFound();
            var book = await _context.Books.Include(b => b.Author).Include(b => b.Category)
                .FirstOrDefaultAsync(b => b.Id == id);
            if (book is null) return NotFound();
            return View(book);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book is not null)
            {
                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Book deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdowns(int? authorId = null, int? categoryId = null)
        {
            ViewBag.AuthorId = new SelectList(await _context.Authors.OrderBy(a => a.FullName).ToListAsync(), "Id", "FullName", authorId);
            ViewBag.CategoryId = new SelectList(await _context.Categories.OrderBy(c => c.Name).ToListAsync(), "Id", "Name", categoryId);
        }
    }
}
