using AssetManagement.API.Data;
using AssetManagement.API.Models;
using AssetManagement.API.DTOs;
using AssetManagement.API.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AssetManagement.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CategoryController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _context.Categories
                .Where(c => !c.IsDeleted)
                .Select(c => new CategoryResponseDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description
                })
                .ToListAsync();

            if (categories.Count == 0) return ResponseHelper.NotFoundWithData(new List<CategoryResponseDto>());
            return ResponseHelper.OK(categories);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategory(int id)
        {
            var category = await _context.Categories
                .Where(c => c.Id == id && !c.IsDeleted)
                .Select(c => new CategoryResponseDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description
                })
                .FirstOrDefaultAsync();

            if (category == null) return ResponseHelper.NotFoundWithData(null);
            return ResponseHelper.OK(category);
        }

        [HttpPost]
        public async Task<IActionResult> PostCategory(CategoryRequestDto request)
        {
            if (request == null) return ResponseHelper.BadRequest("Invalid data.");
            if (string.IsNullOrWhiteSpace(request.Name)) return ResponseHelper.BadRequest("Category Name is required.");

            bool isDuplicate = await _context.Categories
                .AnyAsync(c => c.Name == request.Name && !c.IsDeleted);

            if (isDuplicate)
            {
                return ResponseHelper.BadRequest($"Category name '{request.Name}' already exists.");
            }

            var category = new Category
            {
                Name = request.Name,
                Description = request.Description,
                IsDeleted = false
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return ResponseHelper.Created(category.Id);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutCategory(int id, CategoryRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Name)) return ResponseHelper.BadRequest("Category Name is required.");

            var existingCategory = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
            if (existingCategory == null) return ResponseHelper.NotFound($"Category ID {id} not found.");

            if (request.Name != existingCategory.Name)
            {
                bool isDuplicate = await _context.Categories
                    .AnyAsync(c => c.Name == request.Name && c.Id != id && !c.IsDeleted);

                if (isDuplicate)
                {
                    return ResponseHelper.BadRequest($"Category name '{request.Name}' already exists.");
                }
            }

            existingCategory.Name = request.Name;
            existingCategory.Description = request.Description;

            await _context.SaveChangesAsync();

            return ResponseHelper.Updated();
        }

        // DELETE: Soft Delete
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
            if (category == null) return ResponseHelper.NotFound($"Category ID {id} not found.");

            bool isInUse = await _context.Assets.AnyAsync(a => a.CategoryId == id && !a.IsDeleted);
            if (isInUse)
            {
                return ResponseHelper.Conflict($"Cannot delete Category '{category.Name}' because it contains active assets.");
            }

            category.IsDeleted = true;
            await _context.SaveChangesAsync();

            return ResponseHelper.Deleted();
        }
    }
}