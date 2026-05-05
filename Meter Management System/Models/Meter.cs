using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Meter_Management_System.Models
{
    public class Meter
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Serial Number is mandatory.")]
        [StringLength(20, MinimumLength = 5, ErrorMessage = "Serial Number must be between 5 and 20 characters.")]
        [RegularExpression(@"^[a-zA-Z0-9-]+$", ErrorMessage = "Only letters and numbers allowed.")]
        public string SerialNumber { get; set; } = string.Empty;
        [Required]
        public MeterStatus Status { get; set; } = MeterStatus.OnStock;
        public string? ImageUrl { get; set; }
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public DateTime CreatedAt { get; set; }
        public string? AssignedToUserId { get; set; }

        [ForeignKey("AssignedToUserId")]
        public virtual ApplicationUser? AssignedToUser { get; set; }
    }
}
