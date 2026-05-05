namespace Meter_Management_System_UI_.Models.ViewModel
{
    public class MeterUpdateViewModel
    {
        public int Id { get; set; }
        public string SerialNumber { get; set; }
        public string Status { get; set; } 
        public string? ImageUrl { get; set; }
        public IFormFile? ImageFile { get; set; }
    }
}
