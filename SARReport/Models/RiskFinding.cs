using System.ComponentModel.DataAnnotations;

namespace ProjectSARReport.Models
{
    public class RiskFinding
    {
        public int Id { get; set; }

        public int TransactionAnomalyId { get; set; }

        [Required]
        [MaxLength(50)]
        public string RuleCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        public int RiskPoints { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
