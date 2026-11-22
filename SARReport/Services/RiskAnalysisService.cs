using Microsoft.EntityFrameworkCore;
using ProjectSARReport.Data;
using ProjectSARReport.DTOs;
using ProjectSARReport.Models;

namespace ProjectSARReport.Services
{
    public class RiskAnalysisService : IRiskAnalysisService
    {
        private readonly AppDbContext _context;

        public RiskAnalysisService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<RiskAssessmentDto> AnalyzeAsync(int anomalyId)
        {
            var anomaly = await _context.TransactionAnomalies
                .FirstOrDefaultAsync(x => x.Id == anomalyId);

            if (anomaly == null)
                throw new KeyNotFoundException("Anomaly not found.");

            var findings = new List<RiskFindingDto>();

            // REGUŁA 1: Wysoka wartość transakcji

            if (anomaly.AmountUsd >= 10000)
            {
                findings.Add(new RiskFindingDto
                {
                    RuleCode = "HIGH_VALUE",
                    Description = "Transaction value exceeds the configured threshold.",
                    RiskPoints = 25
                });
            }

            // REGUŁA 2: Adres na liście obserwowanych

            var isWatchlisted = await _context.WatchlistedAddresses
                .AnyAsync(x =>
                    x.IsActive &&
                    (x.Address == anomaly.FromAddress ||
                     x.Address == anomaly.ToAddress));

            if (isWatchlisted)
            {
                findings.Add(new RiskFindingDto
                {
                    RuleCode = "WATCHLIST",
                    Description = "Transaction involves an address on the watchlist.",
                    RiskPoints = 50
                });
            }

            // REGUŁA 3: Wysoka częstotliwość transakcji

            var oneHourAgo = anomaly.DetectedAt.AddHours(-1);

            var transactionCount = await _context.TransactionAnomalies
                .CountAsync(x =>
                    x.Id != anomaly.Id &&
                    x.FromAddress == anomaly.FromAddress &&
                    x.DetectedAt >= oneHourAgo &&
                    x.DetectedAt <= anomaly.DetectedAt);

            // Uwzględniamy analizowaną transakcję
            transactionCount++;

            if (transactionCount >= 5)
            {
                findings.Add(new RiskFindingDto
                {
                    RuleCode = "HIGH_FREQUENCY",
                    Description = "Multiple transactions from the same address within one hour.",
                    RiskPoints = 20
                });
            }

            // REGUŁA 4: Rozpraszanie środków

            var oneDayAgo = anomaly.DetectedAt.AddHours(-24);

            var recipientCount = await _context.TransactionAnomalies
                .Where(x =>
                    x.FromAddress == anomaly.FromAddress &&
                    x.DetectedAt >= oneDayAgo &&
                    x.DetectedAt <= anomaly.DetectedAt)
                .Select(x => x.ToAddress)
                .Distinct()
                .CountAsync();

            if (recipientCount >= 5)
            {
                findings.Add(new RiskFindingDto
                {
                    RuleCode = "MULTIPLE_RECIPIENTS",
                    Description = "Funds are transferred to multiple distinct addresses within 24 hours.",
                    RiskPoints = 15
                });
            }

            // SUMOWANIE PUNKTÓW

            int riskScore = Math.Min(
                findings.Sum(x => x.RiskPoints),
                100
            );

            string riskLevel = riskScore switch
            {
                < 30 => "Low",
                < 50 => "Moderate",
                < 70 => "Elevated",
                _ => "High"
            };

            bool isSuspicious = riskScore >= 70;

            // Zapis wyników w bazie

            anomaly.RiskScore = riskScore;
            anomaly.IsSuspicious = isSuspicious;

            var existingFindings = await _context.RiskFindings
                .Where(x => x.TransactionAnomalyId == anomalyId)
                .ToListAsync();

            _context.RiskFindings.RemoveRange(existingFindings);

            foreach (var finding in findings)
            {
                _context.RiskFindings.Add(new RiskFinding
                {
                    TransactionAnomalyId = anomalyId,
                    RuleCode = finding.RuleCode,
                    Description = finding.Description,
                    RiskPoints = finding.RiskPoints,
                    CreatedAt = DateTime.UtcNow
                });
            }

            await _context.SaveChangesAsync();

            return new RiskAssessmentDto
            {
                RiskScore = riskScore,
                RiskLevel = riskLevel,
                IsSuspicious = isSuspicious,
                Findings = findings
            };
        }
    }
}
