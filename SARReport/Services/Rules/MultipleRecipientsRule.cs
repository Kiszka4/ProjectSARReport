using Microsoft.Extensions.Options;
using ProjectSARReport.Models;
using ProjectSARReport.Options;
using ProjectSARReport.Services.Rules;
using ProjectSARReport.Data;
using Microsoft.EntityFrameworkCore;

namespace ProjectSARReport.Services.Rules
{
    public class MultipleRecipientsRule : IRiskRule
    {
        private readonly RiskOptions _options;
        private readonly AppDbContext _db;
        public MultipleRecipientsRule(IOptions<RiskOptions> options, AppDbContext db)
        {
            _options = options.Value;
            _db = db;
        }
        public async Task<RiskFinding?> EvaluateAsync(
            TransactionAnomaly transaction,
            CancellationToken cancellationToken = default)
        {
            var windowStart = transaction.DetectedAt.AddHours(-_options.MultipleRecipientsWindowHours);

            var recipients = await _db.TransactionAnomalies
                .Where(x =>
                    x.FromAddress == transaction.FromAddress &&
                    x.DetectedAt >= windowStart &&
                    x.DetectedAt <= transaction.DetectedAt)
                .Select(x => x.ToAddress)
                .Distinct()
                .CountAsync(cancellationToken);

            if (recipients >= _options.MultipleRecipientsCount)
            {
                RiskFinding finding = new RiskFinding
                {
                    RuleCode = "MULTIPLE_RECIPIENTS",
                    Description = $"Transaction has {recipients} recipients.",
                    RiskPoints = _options.MultipleRecipientsPoints,
                    CreatedAt = DateTime.UtcNow
                };
                return finding;
            }
            return null;
        }
    
    }
}
