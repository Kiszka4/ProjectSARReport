using Microsoft.Extensions.Options;
using ProjectSARReport.Models;
using ProjectSARReport.Options;
using ProjectSARReport.Services.Rules;
using ProjectSARReport.Data;
using Microsoft.EntityFrameworkCore;

namespace ProjectSARReport.Services.Rules
{
    public class HighFrequencyRule : IRiskRule
    {
        private readonly RiskOptions _options;
        private readonly AppDbContext _db;

        public HighFrequencyRule(IOptions<RiskOptions> options, AppDbContext db)
        {
            _options = options.Value;
            _db = db;
        }
        public async Task<RiskFinding?> EvaluateAsync(
            TransactionAnomaly transaction,
            CancellationToken cancellationToken = default)
        {
            var windowStart = transaction.DetectedAt.AddHours(-_options.HighFrequencyWindowHours);

            var count = await _db.TransactionAnomalies.CountAsync(x =>
                x.FromAddress == transaction.FromAddress &&
                x.DetectedAt >= windowStart &&
                x.DetectedAt <= transaction.DetectedAt,
                cancellationToken);

            if (count >= _options.HighFrequencyCount)
            {
                return new RiskFinding
                {
                    RuleCode = "HIGH_FREQUENCY",
                    Description = "Multiple transactions from the same address within the configured window.",
                    RiskPoints = _options.HighFrequencyPoints,
                    CreatedAt = DateTime.UtcNow
                };
            }

            return null;
        }
    }
}
