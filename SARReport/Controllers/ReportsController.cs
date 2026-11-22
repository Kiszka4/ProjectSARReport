using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectSARReport.Data;
using ProjectSARReport.DTOs;

namespace ProjectSARReport.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ReportsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/reports

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var reports = await _context.SARReports
                .AsNoTracking()
                .Select(x => new SARReportDto
                {
                    Id = x.Id,
                    ReportNumber = x.ReportNumber,
                    TransactionHash = x.TransactionHash,
                    RiskScore = x.RiskScore,
                    SuspicionReason = x.SuspicionReason,
                    Summary = x.Summary,
                    GeneratedAt = x.GeneratedAt,
                    Status = x.Status
                })
                .ToListAsync();

            return Ok(reports);
        }

        // GET: api/reports/5

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var report = await _context.SARReports
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => new SARReportDto
                {
                    Id = x.Id,
                    ReportNumber = x.ReportNumber,
                    TransactionHash = x.TransactionHash,
                    RiskScore = x.RiskScore,
                    SuspicionReason = x.SuspicionReason,
                    Summary = x.Summary,
                    GeneratedAt = x.GeneratedAt,
                    Status = x.Status
                })
                .FirstOrDefaultAsync();

            if (report == null)
                return NotFound();

            return Ok(report);
        }
    }
}
