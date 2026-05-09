using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCommunity.Core.DTOs;
using SmartCommunity.Core.Interfaces;

namespace SmartCommunity.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class HealthController : ControllerBase
    {
        private readonly IHealthService _healthService;

        public HealthController(IHealthService healthService) => _healthService = healthService;

        /// <summary>
        /// 上传健康数据
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Upload([FromBody] HealthDataCreateDto dto)
        {
            var result = await _healthService.UploadAsync(dto);
            return Ok(result);
        }

        /// <summary>
        /// 查询老人健康数据
        /// </summary>
        [HttpGet("elderly/{elderlyId}")]
        public async Task<IActionResult> GetByElderlyId(int elderlyId, [FromQuery] DateTime? start, [FromQuery] DateTime? end)
        {
            var result = await _healthService.GetByElderlyIdAsync(elderlyId, start, end);
            return Ok(result);
        }

        /// <summary>
        /// 获取健康数据统计
        /// </summary>
        [HttpGet("stats/{elderlyId}")]
        public async Task<IActionResult> GetStats(int elderlyId, [FromQuery] int days = 7)
        {
            var result = await _healthService.GetStatsAsync(elderlyId, days);
            return Ok(result);
        }

        /// <summary>
        /// 获取最新健康数据
        /// </summary>
        [HttpGet("latest/{elderlyId}")]
        public async Task<IActionResult> GetLatest(int elderlyId)
        {
            var result = await _healthService.GetLatestAsync(elderlyId);
            return Ok(result);
        }
    }
}
