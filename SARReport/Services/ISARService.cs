using ProjectSARReport.Models;

namespace ProjectSARReport.Services
{
    public interface ISARService
    {
        Task<SARReport> GenerateDraftAsync(int anomalyId);
    }
}
