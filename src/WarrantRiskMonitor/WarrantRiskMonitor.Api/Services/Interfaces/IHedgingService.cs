using WarrantRiskMonitor.Api.Models.DTOs;

namespace WarrantRiskMonitor.Api.Services.Interfaces;

public interface IHedgingService
{
    Task<List<WarrantDto>> GetWarrantsAsync(string? keyword);
    Task<WarrantDto?> GetWarrantByIdAsync(string warrantId);
    Task<CalculationResultDto> CalculateAsync(TrialRequestDto request);
    Task<TrialLogDto> SaveTrialAsync(TrialRequestDto request);
    Task<List<TrialLogDto>> GetRecentTrialsAsync(string warrantId, int take = 10);
}
