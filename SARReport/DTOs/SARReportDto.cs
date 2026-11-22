using ProjectSARReport.Enums;

namespace ProjectSARReport.DTOs
{
    public class SARReportDto
    {
        public int Id { get; set; }

        public string ReportNumber { get; set; } = string.Empty;

        public string TransactionHash { get; set; } = string.Empty;

        public int RiskScore { get; set; }

        public string SuspicionReason { get; set; } = string.Empty;

        public string Summary { get; set; } = string.Empty;

        public DateTime GeneratedAt { get; set; }

        public SARReportStatus Status { get; set; }
    }
}
