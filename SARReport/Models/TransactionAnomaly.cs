namespace ProjectSARReport.Models
{
    public class TransactionAnomaly
    {
        public int Id { get; set; }

        public string TransactionHash { get; set; }

        public string FromAddress { get; set; }

        public string ToAddress { get; set; }

        public decimal Amount { get; set; }

        public int RiskScore { get; set; }

        public string AnomalyType { get; set; }

        public DateTime DetectedAt { get; set; }
    }
}
