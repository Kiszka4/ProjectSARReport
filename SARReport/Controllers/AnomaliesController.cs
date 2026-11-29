using Microsoft.AspNetCore.Mvc;
using ProjectSARReport.Data;
using ProjectSARReport.DTOs;
using ProjectSARReport.Models;
using ProjectSARReport.Services;
using Microsoft.EntityFrameworkCore;

namespace ProjectSARReport.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnomaliesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IRiskAnalysisService _riskService;
        private readonly ISARService _sarService;

        public AnomaliesController(
            AppDbContext context,
            IRiskAnalysisService riskService,
            ISARService sarService)
        {
            _context = context;
            _riskService = riskService;
            _sarService = sarService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateAnomalyDto dto)
        {
            var hash = AddressNormalizer.Normalize(dto.TransactionHash);
            var from = AddressNormalizer.Normalize(dto.FromAddress);
            var to = AddressNormalizer.Normalize(dto.ToAddress);
            if (await _context.TransactionAnomalies.AnyAsync(x => x.TransactionHash == hash))
            {
                return Conflict(new { Message = "Transaction with this hash already exists." });
            }
            var anomaly = new TransactionAnomaly
            {
                TransactionHash = hash,
                FromAddress = from,
                ToAddress = to,
                Amount = dto.Amount,
                AmountUsd = dto.AmountUsd,
                DetectedAt = dto.DetectedAt
            };

            // 1. Zapis transakcji

            _context.TransactionAnomalies.Add(anomaly);

            await _context.SaveChangesAsync();

            // 2. Analiza ryzyka

            var assessment = await _riskService.AnalyzeAsync(anomaly.Id);

            // 3. Generowanie SAR, jeśli spełnione są kryteria

            SARReportDto? reportDto = null;

            if (assessment.IsSuspicious)
            {
                var report = await _sarService.GenerateDraftAsync(anomaly.Id);

                reportDto = new SARReportDto
                {
                    Id = report.Id,
                    ReportNumber = report.ReportNumber,
                    TransactionHash = report.TransactionHash,
                    RiskScore = report.RiskScore,
                    SuspicionReason = report.SuspicionReason,
                    Summary = report.Summary,
                    GeneratedAt = report.GeneratedAt,
                    Status = report.Status
                };
            }

            // 4. Odpowiedź API

            return Ok(new
            {
                Message = assessment.IsSuspicious
                    ? "Suspicious activity detected. SAR draft generated."
                    : "Transaction processed successfully.",

                AnomalyId = anomaly.Id,

                RiskAssessment = assessment,

                SARReport = reportDto
            });
        }
    }
}
