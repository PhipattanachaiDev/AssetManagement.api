using System.ComponentModel.DataAnnotations;

namespace AssetManagement.API.DTOs
{
    public class CategoryRequestDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }
    }

    public class CategoryResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}