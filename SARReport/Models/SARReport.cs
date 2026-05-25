namespace ProjectSARReport.Models
{
    public class SARReport
    {
        public int Id { get; set; }

        public string ReportNumber { get; set; }

        public int TransactionAnomalyId { get; set; }

        public string Description { get; set; }

        public DateTime GeneratedAt { get; set; }

        //public TransactionAnomaly TransactionAnomaly { get; set; }
    }
}
