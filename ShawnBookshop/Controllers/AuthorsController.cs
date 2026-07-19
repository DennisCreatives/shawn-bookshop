using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShawnBookshop.Data;
using ShawnBookshop.Models;

namespace ShawnBookshop.Controllers
{
    [Authorize]
    public class AuthorsController : Controller
    {
        private readonly AppDbContext _context;
        public AuthorsController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index() =>
            View(await _context.Authors.Include(a => a.Books).OrderBy(a => a.FullName).ToListAsync());

        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FullName,Nationality,Bio")] Author author)
        {
            if (ModelState.IsValid)
            {
                _context.Add(author);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Author added successfully.";
                return RedirectToAction(nameof(Index));
            }
            return View(author);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null) return NotFound();
            var author = await _context.Authors.FindAsync(id);
            if (author is null) return NotFound();
            return View(author);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FullName,Nationality,Bio")] Author author)
        {
            if (id != author.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(author);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Author updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            return View(author);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null) return NotFound();
            var author = await _context.Authors.FirstOrDefaultAsync(a => a.Id == id);
            if (author is null) return NotFound();
            return View(author);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var inUse = await _context.Books.AnyAsync(b => b.AuthorId == id);
            if (inUse)
            {
                TempData["Error"] = "Cannot delete author that still has books assigned to them.";
                return RedirectToAction(nameof(Index));
            }
            var author = await _context.Authors.FindAsync(id);
            if (author is not null)
            {
                _context.Authors.Remove(author);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Author deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
