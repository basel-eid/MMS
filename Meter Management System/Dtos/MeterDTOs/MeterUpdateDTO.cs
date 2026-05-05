using Meter_Management_System.Models;

namespace Meter_Management_System.Dtos.MeterDTOs
{
    public class MeterUpdateDTO
    {
        public MeterStatus Status { get; set; }
        public IFormFile? ImageFile { get; set; }
    }
}
