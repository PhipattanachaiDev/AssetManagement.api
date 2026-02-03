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
    public class AssetController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AssetController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAssets()
        {
            var assets = await _context.Assets
                .Include(a => a.Category)
                .Where(a => !a.IsDeleted)
                .Select(a => new AssetResponseDto 
                {
                    Id = a.Id,
                    Name = a.Name,
                    SerialNumber = a.SerialNumber ?? "",
                    CategoryName = a.Category.Name,
                    CategoryDescription = a.Category.Description
                })
                .ToListAsync();

            if (assets.Count == 0) return ResponseHelper.NotFoundWithData(new List<AssetResponseDto>());
            return ResponseHelper.OK(assets);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAsset(int id)
        {
            var asset = await _context.Assets
                .Include(a => a.Category)
                .Where(a => a.Id == id && !a.IsDeleted)
                .Select(a => new AssetResponseDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    SerialNumber = a.SerialNumber ?? "",
                    CategoryName = a.Category.Name,
                    CategoryDescription = a.Category.Description
                })
                .FirstOrDefaultAsync();

            if (asset == null) return ResponseHelper.NotFound($"Asset ID {id} not found.");
            return ResponseHelper.OK(asset);
        }

        [HttpPost]
        public async Task<IActionResult> PostAsset(AssetRequestDto request)
        {
            if (request == null) return ResponseHelper.BadRequest("Invalid data.");
            
            bool categoryExists = await _context.Categories.AnyAsync(c => c.Id == request.CategoryId && !c.IsDeleted);
            if (!categoryExists) return ResponseHelper.NotFound($"Category ID {request.CategoryId} does not exist or is deleted.");

            if (!string.IsNullOrWhiteSpace(request.SerialNumber))
            {
                bool isDuplicate = await _context.Assets.AnyAsync(a => a.SerialNumber == request.SerialNumber && !a.IsDeleted);
                if (isDuplicate) return ResponseHelper.BadRequest($"Serial Number '{request.SerialNumber}' already exists.");
            }

            var asset = new Asset
            {
                Name = request.Name,
                SerialNumber = request.SerialNumber,
                CategoryId = request.CategoryId,
                IsDeleted = false
            };

            _context.Assets.Add(asset);
            await _context.SaveChangesAsync();

            return ResponseHelper.Created(asset.Id);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutAsset(int id, AssetRequestDto request)
        {
            var existingAsset = await _context.Assets.FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted);
            if (existingAsset == null) return ResponseHelper.NotFound($"Asset ID {id} not found.");

            bool categoryExists = await _context.Categories.AnyAsync(c => c.Id == request.CategoryId && !c.IsDeleted);
            if (!categoryExists) return ResponseHelper.NotFound($"Category ID {request.CategoryId} does not exist.");

            if (request.SerialNumber != existingAsset.SerialNumber)
            {
                bool isDuplicate = await _context.Assets
                    .AnyAsync(a => a.SerialNumber == request.SerialNumber && a.Id != id && !a.IsDeleted);
                if (isDuplicate) return ResponseHelper.BadRequest($"Serial Number '{request.SerialNumber}' already exists.");
            }

            existingAsset.Name = request.Name;
            existingAsset.SerialNumber = request.SerialNumber;
            existingAsset.CategoryId = request.CategoryId;

            await _context.SaveChangesAsync();

            return ResponseHelper.Updated();
        }

        // DELETE: Soft Delete
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsset(int id)
        {
            var asset = await _context.Assets.FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted);
            if (asset == null) return ResponseHelper.NotFound($"Asset ID {id} not found.");

            asset.IsDeleted = true;
            await _context.SaveChangesAsync();

            return ResponseHelper.Deleted();
        }
    }
}