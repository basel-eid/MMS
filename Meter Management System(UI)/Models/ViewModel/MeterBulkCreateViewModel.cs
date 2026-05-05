using System.ComponentModel.DataAnnotations;

namespace Meter_Management_System_UI_.Models.ViewModel
{
    public class MeterBulkCreateViewModel
    {
        [Required(ErrorMessage = "Please enter serial numbers.")]
        public string SerialNumbersRaw { get; set; } = string.Empty; 

        public List<string> SerialNumbers =>
            SerialNumbersRaw?.Split(new[] { "\n", "\r\n" }, StringSplitOptions.RemoveEmptyEntries)
                            .Select(s => s.Trim())
                            .Distinct()
                            .ToList() ?? new List<string>();
    }
}
