namespace WarrantRiskMonitor.Api.Models.DTOs;

public record TrialLogDto(
    int LogId,
    string WarrantId,
    decimal MarketPrice,
    decimal TheoryPrice,
    decimal HedgeQty,
    DateTime CreatedTime);