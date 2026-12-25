using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductsApp.Data;
using ProductsApp.Models;

namespace ProductsApp.Controllers;

public class ProductsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProductsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Products
    public async Task<IActionResult> Index(string? searchString, string? category, string? availability)
    {
        var allProducts = await _context.Products
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        var filtered = allProducts.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            var term = searchString.Trim();
            filtered = filtered.Where(p =>
                p.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                (p.Description != null && p.Description.Contains(term, StringComparison.OrdinalIgnoreCase)) ||
                p.Category.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            filtered = filtered.Where(p => string.Equals(p.Category, category, StringComparison.OrdinalIgnoreCase));
        }

        if (availability == "available")
        {
            filtered = filtered.Where(p => p.IsAvailable);
        }
        else if (availability == "unavailable")
        {
            filtered = filtered.Where(p => !p.IsAvailable);
        }

        var result = filtered.ToList();

        ViewBag.Categories = allProducts
            .Select(p => p.Category)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(c => c)
            .ToList();

        ViewBag.CurrentSearch = searchString;
        ViewBag.CurrentCategory = category;
        ViewBag.CurrentAvailability = availability;

        ViewBag.TotalCount = allProducts.Count;
        ViewBag.AvailableCount = allProducts.Count(p => p.IsAvailable);
        ViewBag.OutOfStockCount = allProducts.Count(p => p.StockQuantity == 0);
        ViewBag.TotalInventoryValue = allProducts.Sum(p => p.Price * p.StockQuantity);

        return View(result);
    }

    // GET: Products/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var product = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }

    // GET: Products/Create
    public IActionResult Create()
    {
        return View(new Product { IsAvailable = true });
    }

    // POST: Products/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Description,Category,Price,StockQuantity,IsAvailable")] Product product)
    {
        if (ModelState.IsValid)
        {
            product.CreatedAt = DateTime.UtcNow;
            _context.Add(product);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Product \"{product.Name}\" was created successfully.";
            return RedirectToAction(nameof(Index));
        }

        return View(product);
    }

    // GET: Products/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var product = await _context.Products.FindAsync(id);
        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }

    // POST: Products/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,Category,Price,StockQuantity,IsAvailable")] Product product)
    {
        if (id != product.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                var existing = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
                if (existing == null)
                {
                    return NotFound();
                }

                existing.Name = product.Name;
                existing.Description = product.Description;
                existing.Category = product.Category;
                existing.Price = product.Price;
                existing.StockQuantity = product.StockQuantity;
                existing.IsAvailable = product.IsAvailable;

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Product \"{existing.Name}\" was updated successfully.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductExists(product.Id))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        var original = await _context.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        if (original != null)
        {
            product.CreatedAt = original.CreatedAt;
        }

        return View(product);
    }

    // GET: Products/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var product = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }

    // POST: Products/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product != null)
        {
            var name = product.Name;
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Product \"{name}\" was deleted successfully.";
        }

        return RedirectToAction(nameof(Index));
    }

    private bool ProductExists(int id)
    {
        return _context.Products.Any(e => e.Id == id);
    }
}
