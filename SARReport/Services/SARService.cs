using ProjectSARReport.Models;

namespace ProjectSARReport.Services
{
    public class SARService
    {
        public SARReport GenerateReport(TransactionAnomaly anomaly)
        {
            return new SARReport
            {
                ReportNumber = Guid.NewGuid().ToString(),
                TransactionAnomalyId = anomaly.Id,
                Description = $"Suspicious transaction detected: {anomaly.AnomalyType}",
                GeneratedAt = DateTime.UtcNow
            };
        }
    }
}
