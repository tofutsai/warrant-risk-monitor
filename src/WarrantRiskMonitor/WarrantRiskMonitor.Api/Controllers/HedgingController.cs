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
    }
}
