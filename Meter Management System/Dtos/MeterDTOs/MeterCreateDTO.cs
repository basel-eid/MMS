using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
namespace Meter_Management_System.Dtos.MeterDTOs
{
    public class MeterCreateDTO
    {
        
            [Required]
            [StringLength(20, MinimumLength = 5)]
            [RegularExpression(@"^[a-zA-Z0-9]+$", ErrorMessage = "Only letters and numbers allowed.")]
            public string SerialNumber { get; set; } = string.Empty;

            public IFormFile? ImageFile { get; set; }
    }
}
