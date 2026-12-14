using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WarrantRiskMonitor.Api.Models.DTOs;
using WarrantRiskMonitor.Api.Services.Interfaces;

namespace WarrantRiskMonitor.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HedgingController : ControllerBase
    {
        private readonly IHedgingService _hedgingService;

        public HedgingController(IHedgingService hedgingService)
        {
            _hedgingService = hedgingService;
        }

        /// <summary>
        /// 取得權證導覽列清單（支援代碼關鍵字搜尋）
        /// <param name="keyword"></param>
        /// </summary>
        [HttpGet("warrants")]
        public async Task<ActionResult<List<WarrantDto>>> GetWarrants([FromQuery] string? keyword)
        {
            var result = await _hedgingService.GetWarrantsAsync(keyword);

            return Ok(ApiResponse<List<WarrantDto>>.Ok(result));
        }

        /// <summary>
        /// 取得單一權證明細資料
        /// </summary>
        /// <param name="warrantId"></param>
        /// <returns></returns>
        [HttpGet("warrants/{warrantId}")]
        public async Task<ActionResult<ApiResponse<WarrantDto>>> GetWarrantDetail(string warrantId)
        {
            var warrant = await _hedgingService.GetWarrantByIdAsync(warrantId);
            if (warrant is null)
            {
                return NotFound(ApiResponse<WarrantDto>.Fail($"找不到權證代碼：{warrantId}"));
            }

            return Ok(ApiResponse<WarrantDto>.Ok(warrant));
        }

        /// <summary>
        /// 即時試算（純計算，不寫入 DB）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("calculate")]
        public async Task<ActionResult<ApiResponse<CalculationResultDto>>> Calculate([FromBody] TrialRequestDto request)
        {
            try
            {
                var result = await _hedgingService.CalculateAsync(request);
                return Ok(ApiResponse<CalculationResultDto>.Ok(result, "試算完成"));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ApiResponse<CalculationResultDto>.Fail(ex.Message));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<CalculationResultDto>.Fail(ex.Message));
            }
        }

        /// <summary>
        /// 儲存試算結果
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("trials")]
        public async Task<ActionResult<ApiResponse<TrialLogDto>>> SaveTrial([FromBody] TrialRequestDto request)
        {
            try
            {
                var savedLog = await _hedgingService.SaveTrialAsync(request);
                return Ok(ApiResponse<TrialLogDto>.Ok(savedLog, "試算結果已成功存檔！"));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ApiResponse<TrialLogDto>.Fail(ex.Message));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<TrialLogDto>.Fail(ex.Message));
            }
        }

        /// <summary>
        /// 查詢該檔權證最近 10 筆存檔紀錄
        /// </summary>
        /// <param name="warrantId"></param>
        /// <returns></returns>
        [HttpGet("warrants/{warrantId}/trials")]
        public async Task<ActionResult<ApiResponse<List<TrialLogDto>>>> GetRecentTrials(string warrantId)
        {
            var logs = await _hedgingService.GetRecentTrialsAsync(warrantId, 10);

            return Ok(ApiResponse<List<TrialLogDto>>.Ok(logs));
        }
    }
}
