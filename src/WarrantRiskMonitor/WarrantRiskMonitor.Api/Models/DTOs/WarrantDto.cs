namespace WarrantRiskMonitor.Api.Models.DTOs;

public record WarrantDto(
    string WarrantId,
    decimal StrikePrice,
    decimal ConversionRatio,
    string WarrantType,
    int PositionQty);