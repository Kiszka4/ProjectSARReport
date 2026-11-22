using System.ComponentModel.DataAnnotations;
using ProjectSARReport.Enums;

namespace ProjectSARReport.Models
{
    public class SARReport
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string ReportNumber { get; set; } = string.Empty;

        public int TransactionAnomalyId { get; set; }

        [MaxLength(66)]
        public string TransactionHash { get; set; } = string.Empty;

        [MaxLength(42)]
        public string FromAddress { get; set; } = string.Empty;

        [MaxLength(42)]
        public string ToAddress { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public decimal? AmountUsd { get; set; }

        public int RiskScore { get; set; }

        [Required]
        public string SuspicionReason { get; set; } = string.Empty;

        [Required]
        public string Summary { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime GeneratedAt { get; set; }

        public SARReportStatus Status { get; set; }
            = SARReportStatus.Draft;
    }
}
