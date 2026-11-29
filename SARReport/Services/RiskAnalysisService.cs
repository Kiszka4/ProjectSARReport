using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ProjectSARReport.Data;
using ProjectSARReport.DTOs;
using ProjectSARReport.Models;
using ProjectSARReport.Options;
using ProjectSARReport.Services.Rules;

namespace ProjectSARReport.Services
{
    public class RiskAnalysisService : IRiskAnalysisService
    {
        private readonly AppDbContext _context;
        private readonly IEnumerable<IRiskRule> _rules;
        private readonly RiskOptions _options;

        public RiskAnalysisService(
            AppDbContext context,
            IEnumerable<IRiskRule> rules,
            IOptions<RiskOptions> options)
        {
            _context = context;
            _rules = rules;
            _options = options.Value;
        }

        public async Task<RiskAssessmentDto> AnalyzeAsync(int anomalyId)
        {
            var anomaly = await _context.TransactionAnomalies
                .FirstOrDefaultAsync(x => x.Id == anomalyId);

            if (anomaly == null)
                throw new KeyNotFoundException("Anomaly not found.");

            var findings = new List<RiskFinding>();

            foreach (var rule in _rules)
            {
                var finding = await rule.EvaluateAsync(anomaly);
                if (finding != null)
                    findings.Add(finding);
            }

            var riskScore = Math.Min(findings.Sum(x => x.RiskPoints), 100);
            var isSuspicious = riskScore >= _options.SuspiciousScore;

            anomaly.RiskScore = riskScore;
            anomaly.IsSuspicious = isSuspicious;

            var existing = await _context.RiskFindings
                .Where(x => x.TransactionAnomalyId == anomalyId)
                .ToListAsync();

            _context.RiskFindings.RemoveRange(existing);

            foreach (var finding in findings)
            {
                finding.TransactionAnomalyId = anomalyId;
                _context.RiskFindings.Add(finding);
            }

            await _context.SaveChangesAsync();

            return new RiskAssessmentDto
            {
                RiskScore = riskScore,
                RiskLevel = Level(riskScore),
                IsSuspicious = isSuspicious,
                Findings = findings.Select(x => new RiskFindingDto
                {
                    RuleCode = x.RuleCode,
                    Description = x.Description,
                    RiskPoints = x.RiskPoints
                }).ToList()
            };
        }

        private string Level(int score)
        {
            if (score >= _options.SuspiciousScore)
                return "High";
            if (score >= _options.ElevatedFrom)
                return "Elevated";
            if (score >= _options.ModerateFrom)
                return "Moderate";
            return "Low";
        }
    }
}