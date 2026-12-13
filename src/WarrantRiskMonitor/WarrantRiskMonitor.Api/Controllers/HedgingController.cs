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
        /// </summary>
        [HttpGet("warrants")]
        public async Task<ActionResult<List<WarrantDto>>> GetWarrants([FromQuery] string? keyword)
        {
            var result = await _hedgingService.GetWarrantsAsync(keyword);

            return Ok(ApiResponse<List<WarrantDto>>.Ok(result));
        }
    }
}
