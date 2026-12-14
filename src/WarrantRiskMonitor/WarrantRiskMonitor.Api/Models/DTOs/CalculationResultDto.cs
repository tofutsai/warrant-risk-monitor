namespace WarrantRiskMonitor.Api.Models.DTOs;

public record CalculationResultDto(
    string WarrantId,
    decimal MarketPrice,
    decimal StrikePrice,
    decimal ConversionRatio,
    string WarrantType,
    int PositionQty,
    decimal Delta,
    decimal TheoryPrice,
    decimal HedgeQty);