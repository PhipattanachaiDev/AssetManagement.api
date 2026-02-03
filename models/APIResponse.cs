using System.Text.Json.Serialization;

namespace AssetManagement.API.Models
{
    public class ApiResponse
    {
        public bool Success { get; set; }
        public int Status { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow; 
        public string Message { get; set; } = string.Empty;
        
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public object? Data { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? CreateId { get; set; }
    }
}