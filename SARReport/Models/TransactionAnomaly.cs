using System.ComponentModel.DataAnnotations;

namespace ProjectSARReport.Models
{
    public class TransactionAnomaly
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(66)]
        public string TransactionHash { get; set; } = string.Empty;

        [Required]
        [MaxLength(42)]
        public string FromAddress { get; set; } = string.Empty;

        [Required]
        [MaxLength(42)]
        public string ToAddress { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        // Wartość transakcji przeliczona na USD
        public decimal? AmountUsd { get; set; }

        public int RiskScore { get; set; }

        public bool IsSuspicious { get; set; }

        [MaxLength(100)]
        public string? AnomalyType { get; set; }

        public DateTime DetectedAt { get; set; }

    }
}
