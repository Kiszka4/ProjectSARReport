using Microsoft.AspNetCore.Mvc;
using ProjectSARReport.Data;
using ProjectSARReport.Models;
using ProjectSARReport.Services;

namespace ProjectSARReport.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnomaliesController : Controller
    {
        private readonly AppDbContext _context;
        private readonly SARService _sarService;

        public AnomaliesController(AppDbContext context, SARService sarService)
        {
            _context = context;
            _sarService = sarService;
        }

        
        [HttpPost]
        public async Task<IActionResult> Create(TransactionAnomaly anomaly)
        {
            _context.TransactionAnomalies.Add(anomaly);
            await _context.SaveChangesAsync();

            if (anomaly.RiskScore >= 70)
            {
                var report = _sarService.GenerateReport(anomaly);

                _context.SARReports.Add(report);

                await _context.SaveChangesAsync();

                return Ok(report);
            }

            return Ok(anomaly);
        }
        
    }
}
