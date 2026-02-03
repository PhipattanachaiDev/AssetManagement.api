using System.ComponentModel.DataAnnotations;

namespace AssetManagement.API.DTOs
{
    public class AssetRequestDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string SerialNumber { get; set; } = string.Empty;

        [Required]
        public int CategoryId { get; set; } 
    }

    public class AssetResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;
        public string? CategoryDescription { get; set; }
    }
}