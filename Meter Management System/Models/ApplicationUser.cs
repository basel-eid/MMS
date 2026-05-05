using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
namespace Meter_Management_System.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required(ErrorMessage = "Full Name is required.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Full Name must be between 3 and 50 characters.")]
        public string FullName { get; set; } = string.Empty;
        public virtual ICollection<Meter> Meters { get; set; } = new List<Meter>();
    }
}
