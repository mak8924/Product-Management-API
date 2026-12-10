using API.Data;
using API.DTOs;
using API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    // مسؤول عن عمليات CRUD الخاصة بالأقسام
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }

        // عرض جميع الأقسام
        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            var categories = await _context.Categories
                .OrderBy(c => c.Id)
                .ToListAsync();

            return Ok(categories);
        }

        // عرض قسم محدد
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            var category = await _context.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
            {
                return NotFound(new { message = "Category not found." });
            }

            return Ok(category);
        }

        // إضافة قسم جديد
        [HttpPost]
        public async Task<IActionResult> CreateCategory(CategoryDto categoryDto)
        {
            var normalizedName = categoryDto.Name.Trim().ToLower();

            var exists = await _context.Categories
                .AnyAsync(c => c.Name.Trim().ToLower() == normalizedName);

            if (exists)
            {
                return Conflict(new
                {
                    message = "A category with this name already exists."
                });
            }

            var category = new Category
            {
                Name = categoryDto.Name.Trim()
            };

            _context.Categories.Add(category);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetCategoryById),
                new { id = category.Id },
                category);
        }

        // تعديل اسم القسم
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(
            int id,
            CategoryDto categoryDto)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
            {
                return NotFound(new
                {
                    message = "Category not found."
                });
            }

            var newName = categoryDto.Name.Trim();

            // إذا لم يتغير الاسم، لا نحتاج إلى فحص التكرار أو التحديث
            if (string.Equals(
                category.Name.Trim(),
                newName,
                StringComparison.OrdinalIgnoreCase))
            {
                return Ok(category);
            }

            // التحقق من عدم وجود قسم آخر بالاسم الجديد
            var normalizedName = newName.ToLower();

            var exists = await _context.Categories.AnyAsync(c =>
                c.Id != id &&
                c.Name.Trim().ToLower() == normalizedName);

            if (exists)
            {
                return Conflict(new
                {
                    message = "A category with this name already exists."
                });
            }

            category.Name = newName;

            await _context.SaveChangesAsync();

            return Ok(category);
        }

        // حذف قسم
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
            {
                return NotFound(new { message = "Category not found." });
            }

            var hasProducts = await _context.Products
                .AnyAsync(p => p.CategoryId == id);

            if (hasProducts)
            {
                return BadRequest(new
                {
                    message = "Cannot delete a category that contains products."
                });
            }

            _context.Categories.Remove(category);

            await _context.SaveChangesAsync();

            return Ok(new { message = "Category deleted successfully." });
        }
    }
}
