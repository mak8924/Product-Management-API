using API.Data;
using API.DTOs;
using API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    // مسؤول عن تنفيذ عمليات CRUD الخاصة بالمنتجات
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context)
        {
            _context = context;
        }

        // عرض جميع المنتجات مع اسم القسم
        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _context.Products
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Description,
                    p.Price,
                    p.StockQuantity,
                    p.CategoryId,
                    CategoryName = p.Category.Name
                })
                .ToListAsync();

            return Ok(products);
        }

        // عرض منتج محدد باستخدام Id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return NotFound(new { message = "Product not found." });
            }

            return Ok(new
            {
                product.Id,
                product.Name,
                product.Description,
                product.Price,
                product.StockQuantity,
                product.CategoryId,
                Category = product.Category == null ? null : new
                {
                    product.Category.Id,
                    product.Category.Name
                }
            });
        }

        // إضافة منتج جديد
        [HttpPost]
        public async Task<IActionResult> CreateProduct(ProductDto productDto)
        {
            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == productDto.CategoryId);

            if (!categoryExists)
            {
                return BadRequest(new { message = "Category not found." });
            }

            var product = new Product
            {
                Name = productDto.Name,
                Description = productDto.Description,
                Price = productDto.Price,
                StockQuantity = productDto.StockQuantity,
                CategoryId = productDto.CategoryId
            };

            _context.Products.Add(product);

            await _context.SaveChangesAsync();

            var result = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.Id == product.Id)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Description,
                    p.Price,
                    p.StockQuantity,
                    p.CategoryId,
                    Category = p.Category == null ? null : new
                    {
                        p.Category.Id,
                        p.Category.Name
                    }
                })
                .FirstAsync();

            return CreatedAtAction(
                nameof(GetProductById),
                new { id = product.Id },
                result);
        }

        // تعديل بيانات منتج
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(
            int id,
            ProductDto productDto)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound(new { message = "Product not found." });
            }

            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == productDto.CategoryId);

            if (!categoryExists)
            {
                return BadRequest(new { message = "Category not found." });
            }

            product.Name = productDto.Name;
            product.Description = productDto.Description;
            product.Price = productDto.Price;
            product.StockQuantity = productDto.StockQuantity;
            product.CategoryId = productDto.CategoryId;

            await _context.SaveChangesAsync();

            var result = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.Id == product.Id)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Description,
                    p.Price,
                    p.StockQuantity,
                    p.CategoryId,
                    Category = p.Category == null ? null : new
                    {
                        p.Category.Id,
                        p.Category.Name
                    }
                })
                .FirstAsync();

            return Ok(result);
        }

        // حذف منتج
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound(new { message = "Product not found." });
            }

            _context.Products.Remove(product);

            await _context.SaveChangesAsync();

            return Ok(new { message = "Product deleted successfully." });
        }
    }
}
