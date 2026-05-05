using System.ComponentModel.DataAnnotations;

namespace Meter_Management_System.Dtos.MeterDTOs
{
    public class BulkMeterUploadDto
    {
        [Required]
        public List<string> SerialNumbers { get; set; } = new List<string>();
    }
}
