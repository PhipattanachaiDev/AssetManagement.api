using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;

namespace AssetManagement.API.Models
{
    public class Category
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; } 
        
        // เพิ่มบรรทัดนี้ (Soft Delete)
        public bool IsDeleted { get; set; } = false;

        [JsonIgnore]
        public List<Asset> Assets { get; set; } = new();
    }
}