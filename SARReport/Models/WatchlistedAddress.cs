using System.ComponentModel.DataAnnotations;

namespace ProjectSARReport.Models
{
    public class WatchlistedAddress
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(42)]
        public string Address { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Reason { get; set; } = string.Empty;

        public DateTime AddedAt { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
