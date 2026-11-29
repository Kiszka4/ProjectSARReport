using ProjectSARReport.Models;

namespace ProjectSARReport.Services.Rules
{
    public interface IRiskRule
    {
        Task<RiskFinding?> EvaluateAsync(
            TransactionAnomaly transaction,
            CancellationToken cancellationToken = default);
    }
}
