using Microsoft.EntityFrameworkCore;
using WarrantRiskMonitor.Api.Models.DTOs;
using WarrantRiskMonitor.Api.Models.EF.DataAccess;
using WarrantRiskMonitor.Api.Services.Interfaces;

namespace WarrantRiskMonitor.Api.Services;

public class HedgingService : IHedgingService
{
    private readonly WarrantDbContext _context;

    public HedgingService(WarrantDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// 權證導覽列（支援代碼關鍵字搜尋）
    /// </summary>
    /// <param name="keyword"></param>
    /// <returns>權證資料</returns>
    public async Task<List<WarrantDto>> GetWarrantsAsync(string? keyword)
    {
        var query = _context.WarrantMasters.AsNoTracking();

        if (string.IsNullOrWhiteSpace(keyword) is false)
        {
            var normalized = keyword.Trim().ToUpper();
            query = query.Where(w => w.WarrantId.Contains(normalized));
        }

        return await query
            .OrderBy(w => w.WarrantId)
            .Select(w => new WarrantDto(
                w.WarrantId,
                w.StrikePrice,
                w.ConversionRatio,
                w.WarrantType,
                w.PositionQty))
            .ToListAsync();
    }

    /// <summary>
    /// 取得單一權證明細資料
    /// </summary>
    /// <param name="warrantId"></param>
    /// <returns></returns>
    public async Task<WarrantDto?> GetWarrantByIdAsync(string warrantId)
    {
        var normalizedId = warrantId.Trim().ToUpper();

        return await _context.WarrantMasters
            .AsNoTracking()
            .Where(w => w.WarrantId == normalizedId)
            .Select(w => new WarrantDto(
                w.WarrantId,
                w.StrikePrice,
                w.ConversionRatio,
                w.WarrantType,
                w.PositionQty))
            .FirstOrDefaultAsync();
    }

}
