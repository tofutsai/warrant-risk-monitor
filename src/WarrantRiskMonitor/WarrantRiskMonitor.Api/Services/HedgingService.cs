using Microsoft.EntityFrameworkCore;
using WarrantRiskMonitor.Api.Models.DTOs;
using WarrantRiskMonitor.Api.Models.EF.Data;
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

    /// <summary>
    /// 即時試算（純計算，不寫入 DB）
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public async Task<CalculationResultDto> CalculateAsync(TrialRequestDto request)
    {
        ValidateMarketPrice(request.MarketPrice);

        var warrant = await FindWarrantOrThrowAsync(request.WarrantId);
        return ComputeHedging(warrant, request.MarketPrice);
    }

    /// <summary>
    /// 儲存試算結果
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public async Task<TrialLogDto> SaveTrialAsync(TrialRequestDto request)
    {
        ValidateMarketPrice(request.MarketPrice);

        var warrant = await FindWarrantOrThrowAsync(request.WarrantId);
        var calc = ComputeHedging(warrant, request.MarketPrice);

        var log = new WarrantTrialLog
        {
            WarrantId = warrant.WarrantId,
            MarketPrice = calc.MarketPrice,
            TheoryPrice = calc.TheoryPrice,
            HedgeQty = calc.HedgeQty,
            CreatedTime = DateTime.Now
        };

        _context.WarrantTrialLogs.Add(log);
        await _context.SaveChangesAsync();

        return new TrialLogDto(
            log.LogId,
            log.WarrantId,
            log.MarketPrice,
            log.TheoryPrice,
            log.HedgeQty,
            log.CreatedTime);
    }

    /// <summary>
    /// 查詢該檔權證最近 10 筆存檔紀錄
    /// </summary>
    /// <param name="warrantId"></param>
    /// <param name="take"></param>
    /// <returns></returns>
    public async Task<List<TrialLogDto>> GetRecentTrialsAsync(string warrantId, int take = 10)
    {
        var normalizedId = warrantId.Trim().ToUpper();

        return await _context.WarrantTrialLogs
            .AsNoTracking()
            .Where(t => t.WarrantId == normalizedId)
            .OrderByDescending(t => t.CreatedTime)
            .ThenByDescending(t => t.LogId)
            .Take(take)
            .Select(t => new TrialLogDto(
                t.LogId,
                t.WarrantId,
                t.MarketPrice,
                t.TheoryPrice,
                t.HedgeQty,
                t.CreatedTime))
            .ToListAsync();
    }

    #region private methods

    private static void ValidateMarketPrice(decimal marketPrice)
    {
        if (marketPrice <= 0m)
        {
            throw new ArgumentException("標的股價必須大於 0，禁止進行試算與存檔。");
        }
    }

    private async Task<WarrantMaster> FindWarrantOrThrowAsync(string warrantId)
    {
        if (string.IsNullOrWhiteSpace(warrantId))
        {
            throw new ArgumentException("請提供有效的權證代碼。");
        }

        var normalizedId = warrantId.Trim().ToUpper();
        var warrant = await _context.WarrantMasters
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.WarrantId == normalizedId);

        return warrant ?? throw new KeyNotFoundException($"找不到權證代碼：{normalizedId}");
    }

    private static CalculationResultDto ComputeHedging(WarrantMaster warrant, decimal marketPrice)
    {
        var isCall = string.Equals(warrant.WarrantType, "CALL", StringComparison.OrdinalIgnoreCase);

        // 1. 理論價值計算
        // CALL: Max(0, (標的價 - 履約價) * 行使比例)
        // PUT:  Max(0, (履約價 - 標的價) * 行使比例)
        decimal rawIntrinsicValue = isCall
            ? (marketPrice - warrant.StrikePrice) * warrant.ConversionRatio
            : (warrant.StrikePrice - marketPrice) * warrant.ConversionRatio;

        decimal theoryPrice = Math.Round(Math.Max(0m, rawIntrinsicValue), 4, MidpointRounding.AwayFromZero);

        // 2. Delta 簡化模型判斷
        // 價內 (ITM): 標的價 > 履約價(Call) 或 標的價 < 履約價(Put) -> 0.8
        // 價平 (ATM): 標的價 == 履約價 -> 0.5
        // 價外 (OTM): 其餘狀況 -> 0.2
        decimal delta;
        if (marketPrice == warrant.StrikePrice)
        {
            delta = 0.5m;
        }
        else if ((isCall && marketPrice > warrant.StrikePrice) || (isCall is false && marketPrice < warrant.StrikePrice))
        {
            delta = 0.8m;
        }
        else
        {
            delta = 0.2m;
        }

        // 3. 避險張數 = 庫存張數 * 行使比例 * Delta
        decimal hedgeQty = Math.Round(
            warrant.PositionQty * warrant.ConversionRatio * delta,
            2,
            MidpointRounding.AwayFromZero);

        return new CalculationResultDto(
            warrant.WarrantId,
            marketPrice,
            warrant.StrikePrice,
            warrant.ConversionRatio,
            warrant.WarrantType,
            warrant.PositionQty,
            delta,
            theoryPrice,
            hedgeQty);
    }

    #endregion
}
