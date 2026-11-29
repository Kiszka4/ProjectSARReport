using Microsoft.Extensions.Options;
using ProjectSARReport.Models;
using ProjectSARReport.Options;
using ProjectSARReport.Services.Rules;
using ProjectSARReport.Data;
using Microsoft.EntityFrameworkCore;

namespace ProjectSARReport.Services.Rules
{
    public class StructuringRule : IRiskRule
    {
        private readonly RiskOptions _options;
        private readonly AppDbContext _db;
        public StructuringRule(IOptions<RiskOptions> options, AppDbContext db)
        {
            _options = options.Value;
            _db = db;
        }
        public async Task<RiskFinding?> EvaluateAsync(
            TransactionAnomaly transaction,
            CancellationToken cancellationToken = default)
        {
            var bandFrom = _options.ReportingThresholdUsd * _options.StructuringBandRatio;
            var windowStart = transaction.DetectedAt.AddHours(-_options.StructuringWindowHours);

            var count = await _db.TransactionAnomalies.CountAsync(x =>
                x.FromAddress == transaction.FromAddress &&
                x.DetectedAt >= windowStart &&
                x.DetectedAt <= transaction.DetectedAt &&
                x.AmountUsd >= bandFrom &&
                x.AmountUsd < _options.ReportingThresholdUsd,
                cancellationToken);

            if (count >= _options.StructuringCount)
            {
                RiskFinding finding = new RiskFinding
                {
                    RuleCode = "STRUCTURING",
                    Description = "Transaction is part of a structuring pattern.",
                    RiskPoints = _options.StructuringPoints,
                    CreatedAt = DateTime.UtcNow
                };
                return finding;
            }
            return null;
        }
    }
}
