using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BlazorServer.Data;
using BlazorServer.Models;

namespace BlazorServer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(AppDbContext db, ILogger<ProductsController> logger)
    {
        _db = db;
        _logger = logger;
    }

    // GET /api/products
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? category = null,
        [FromQuery] string? search = null,
        [FromQuery] bool? onlyActive = null,
        [FromQuery] string? sort = "id",
        [FromQuery] string? order = "asc")
    {
        try
        {
            IQueryable<Product> query = _db.Products;

            if (!string.IsNullOrWhiteSpace(category))
                query = query.Where(p => p.Category == category);

            // Умный поиск (регистронезависимый)
            if (!string.IsNullOrWhiteSpace(search))
            {
                var lowerSearch = search.ToLower();
                query = query.Where(p =>
                    p.Name.ToLower().Contains(lowerSearch) ||
                    (p.Description != null && p.Description.ToLower().Contains(lowerSearch)) ||
                    (p.Category != null && p.Category.ToLower().Contains(lowerSearch)));
            }

            if (onlyActive.HasValue)
                query = query.Where(p => p.IsActive == onlyActive.Value);

            // Сортировка
            query = (sort?.ToLower(), order?.ToLower()) switch
            {
                ("name", "desc") => query.OrderByDescending(p => p.Name),
                ("name", _) => query.OrderBy(p => p.Name),
                ("price", "desc") => query.OrderByDescending(p => (double)p.Price),
                ("price", _) => query.OrderBy(p => (double)p.Price),
                ("qty", "desc") => query.OrderByDescending(p => p.Quantity),
                ("qty", _) => query.OrderBy(p => p.Quantity),
                ("date", "desc") => query.OrderByDescending(p => p.CreatedAt),
                ("date", _) => query.OrderBy(p => p.CreatedAt),
                (_, "desc") => query.OrderByDescending(p => p.Id),
                _ => query.OrderBy(p => p.Id),
            };

            var products = await query.ToListAsync();
            return Ok(products);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка");
            return StatusCode(500, new { message = "Внутренняя ошибка сервера" });
        }
    }

    // GET /api/products/smart-search?q=текст
    [HttpGet("smart-search")]
    public async Task<IActionResult> SmartSearch([FromQuery] string q)
    {
        if (string.IsNullOrWhiteSpace(q))
            return Ok(new List<Product>());
        
        var lowerQ = q.ToLower().Trim();
        
        var products = await _db.Products
            .Where(p => p.IsActive)
            .ToListAsync();
        
        var results = products
            .Where(p => 
                p.Name.ToLower().Contains(lowerQ) ||
                (p.Description != null && p.Description.ToLower().Contains(lowerQ)) ||
                (p.Category != null && p.Category.ToLower().Contains(lowerQ)))
            .OrderBy(p => !p.Name.ToLower().StartsWith(lowerQ))
            .ThenBy(p => p.Name)
            .ToList();
        
        return Ok(results);
    }

    // GET /api/products/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null)
            return NotFound(new { message = $"Товар с ID={id} не найден" });
        return Ok(product);
    }

    // POST /api/products
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Product product)
    {
        product.Id = 0;
        product.CreatedAt = DateTime.UtcNow;
        product.Name = product.Name?.Trim() ?? string.Empty;
        product.Description = product.Description?.Trim() ?? string.Empty;
        product.Category = product.Category?.Trim() ?? string.Empty;

        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    // PUT /api/products/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Product updated)
    {
        var existing = await _db.Products.FindAsync(id);
        if (existing is null)
            return NotFound(new { message = $"Товар с ID={id} не найден" });

        existing.Name = updated.Name?.Trim() ?? string.Empty;
        existing.Description = updated.Description?.Trim() ?? string.Empty;
        existing.Price = updated.Price;
        existing.Quantity = updated.Quantity;
        existing.Category = updated.Category?.Trim() ?? string.Empty;
        existing.IsActive = updated.IsActive;

        await _db.SaveChangesAsync();
        return Ok(existing);
    }

    // DELETE /api/products/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null)
            return NotFound(new { message = $"Товар с ID={id} не найден" });

        _db.Products.Remove(product);
        await _db.SaveChangesAsync();
        return Ok(new { message = $"Товар '{product.Name}' удалён" });
    }

    // GET /api/products/categories
    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories()
    {
        var cats = await _db.Products
            .Select(p => p.Category)
            .Where(c => !string.IsNullOrEmpty(c))
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();
        return Ok(cats);
    }

    // GET /api/products/stats
    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var total = await _db.Products.CountAsync();
        var totalValue = total > 0
            ? await _db.Products.SumAsync(p => (double)p.Price * p.Quantity)
            : 0.0;
        var avgPrice = total > 0
            ? await _db.Products.AverageAsync(p => (double)p.Price)
            : 0.0;

        var stats = new
        {
            Total = total,
            Active = await _db.Products.CountAsync(p => p.IsActive),
            Inactive = await _db.Products.CountAsync(p => !p.IsActive),
            TotalValue = (decimal)totalValue,
            AvgPrice = avgPrice,
            Categories = await _db.Products.Select(p => p.Category).Distinct().CountAsync()
        };
        return Ok(stats);
    }
}