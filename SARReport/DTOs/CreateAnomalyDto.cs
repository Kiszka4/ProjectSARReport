using System.ComponentModel.DataAnnotations;

namespace ProjectSARReport.DTOs
{
    public class CreateAnomalyDto
    {
        [Required]
        [MaxLength(66)]
        public string TransactionHash { get; set; } = string.Empty;

        [Required]
        [MaxLength(42)]
        public string FromAddress { get; set; } = string.Empty;

        [Required]
        [MaxLength(42)]
        public string ToAddress { get; set; } = string.Empty;

        [Range(typeof(decimal), "0,000000000000000001", "79228162514264337593543950335")]
        public decimal Amount { get; set; }

        [Range(typeof(decimal), "0", "79228162514264337593543950335")]
        public decimal? AmountUsd { get; set; }

        public DateTime DetectedAt { get; set; }
    }
}
