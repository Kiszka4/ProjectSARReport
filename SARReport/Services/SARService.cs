using Microsoft.EntityFrameworkCore;
using ProjectSARReport.Data;
using ProjectSARReport.Enums;
using ProjectSARReport.Models;

namespace ProjectSARReport.Services;

public class SARService : ISARService
{
    private readonly AppDbContext _context;

    public SARService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<SARReport> GenerateDraftAsync(int anomalyId)
    {
        var anomaly = await _context.TransactionAnomalies
            .FirstOrDefaultAsync(x => x.Id == anomalyId);

        if (anomaly == null)
            throw new KeyNotFoundException("Anomaly not found.");

        if (!anomaly.IsSuspicious)
            throw new InvalidOperationException(
                "A report cannot be generated for a transaction that has not met the risk criteria.");

        // Sprawdzenie, czy raport już istnieje

        var existingReport = await _context.SARReports
            .FirstOrDefaultAsync(x =>
                x.TransactionAnomalyId == anomalyId);

        if (existingReport != null)
            return existingReport;

        // Pobranie powodów wykrycia anomalii

        var findings = await _context.RiskFindings
            .Where(x => x.TransactionAnomalyId == anomalyId)
            .ToListAsync();

        string suspicionReason = string.Join(
            Environment.NewLine,
            findings.Select(x =>
                $"{x.RuleCode}: {x.Description} (+{x.RiskPoints} points)")
        );

        string summary =
            $"A potentially suspicious cryptocurrency transaction " +
            $"was identified. Transaction hash: {anomaly.TransactionHash}. " +
            $"Risk score: {anomaly.RiskScore}/100. " +
            $"The transaction requires further review by an analyst.";

        var report = new SARReport
        {
            ReportNumber = $"SAR-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}"[..21],

            TransactionAnomalyId = anomaly.Id,

            TransactionHash = anomaly.TransactionHash,

            FromAddress = anomaly.FromAddress,

            ToAddress = anomaly.ToAddress,

            Amount = anomaly.Amount,

            AmountUsd = anomaly.AmountUsd,

            RiskScore = anomaly.RiskScore,

            SuspicionReason = suspicionReason,

            Summary = summary,

            GeneratedAt = DateTime.UtcNow,

            Status = SARReportStatus.Draft
        };

        _context.SARReports.Add(report);

        await _context.SaveChangesAsync();

        return report;
    }
}