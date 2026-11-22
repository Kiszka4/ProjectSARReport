namespace ProjectSARReport.DTOs
{
    public class RiskFindingDto
    {
        public string RuleCode { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public int RiskPoints { get; set; }
    }

    public class RiskAssessmentDto
    {
        public int RiskScore { get; set; }

        public string RiskLevel { get; set; } = string.Empty;

        public bool IsSuspicious { get; set; }

        public List<RiskFindingDto> Findings { get; set; } = new();
    }
}
