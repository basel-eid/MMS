using System.Text.Json.Serialization;

namespace Meter_Management_System.Dtos.MeterDTOs
{
    public class MeterReadDTO
    {
        public int Id { get; set; }
        public string SerialNumber { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty; 
        public string? ImageUrl { get; set; }
        public string? AssignedToUserName { get; set; }
        [JsonIgnore]
        public string? AssignedToUserId { get; set; }
    }
}
