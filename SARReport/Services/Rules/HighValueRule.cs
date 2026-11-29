using Microsoft.Extensions.Options;
using ProjectSARReport.Models;
using ProjectSARReport.Options;
using ProjectSARReport.Services.Rules;

namespace ProjectSARReport.Services.Rules
{
    public class HighValueRule : IRiskRule
    {
        private readonly RiskOptions _options;
        public HighValueRule(IOptions<RiskOptions> options)
        {
            _options = options.Value;
        }
        public Task<RiskFinding?> EvaluateAsync(
            TransactionAnomaly transaction,
            CancellationToken cancellationToken = default)
        {
            if (transaction.AmountUsd >= _options.ReportingThresholdUsd)
            {
                RiskFinding finding = new RiskFinding
                {
                    RuleCode = "HIGH_VALUE",
                    Description = "Transaction value exceeds the configured threshold.",
                    RiskPoints = _options.HighValuePoints,
                    CreatedAt = DateTime.UtcNow
                };
                return Task.FromResult<RiskFinding?>(finding);
            }
            return Task.FromResult<RiskFinding?>(null);
        }
    }
}
