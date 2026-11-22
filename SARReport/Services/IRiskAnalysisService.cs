using ProjectSARReport.DTOs;

namespace ProjectSARReport.Services
{
    public interface IRiskAnalysisService
    {
        Task<RiskAssessmentDto> AnalyzeAsync(int anomalyId);
    }
}
