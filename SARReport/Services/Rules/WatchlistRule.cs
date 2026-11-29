using Microsoft.Extensions.Options;
using ProjectSARReport.Models;
using ProjectSARReport.Options;
using ProjectSARReport.Services.Rules;
using ProjectSARReport.Data;
using Microsoft.EntityFrameworkCore;

namespace ProjectSARReport.Services.Rules
{
    public class WatchlistRule : IRiskRule
    {
        private readonly RiskOptions _options;
        private readonly AppDbContext _db;

        public WatchlistRule(IOptions<RiskOptions> options, AppDbContext db)
        {
            _options = options.Value;
            _db = db;
        }
        public async Task<RiskFinding?> EvaluateAsync(
            TransactionAnomaly transaction,
            CancellationToken cancellationToken = default)
        {
            var listed = await _db.WatchlistedAddresses.AnyAsync(x =>
                x.IsActive &&
                (x.Address.ToLower() == transaction.FromAddress ||
                 x.Address.ToLower() == transaction.ToAddress),
                cancellationToken);

            if (listed)
            {
                RiskFinding finding = new RiskFinding
                {
                    RuleCode = "WATCHLIST",
                    Description = "Transaction involves a watchlisted entity.",
                    RiskPoints = _options.WatchlistPoints,
                    CreatedAt = DateTime.UtcNow
                };
                return finding;
            }
            return null;
        }
    }
}
