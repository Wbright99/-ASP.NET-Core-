using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCommunity.Core.DTOs;
using SmartCommunity.Core.Interfaces;

namespace SmartCommunity.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SafetyZoneController : ControllerBase
    {
        private readonly ISafetyZoneService _safetyZoneService;

        public SafetyZoneController(ISafetyZoneService safetyZoneService) => _safetyZoneService = safetyZoneService;

        /// <summary>
        /// 创建安全区域
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Family")]
        public async Task<IActionResult> Create([FromBody] SafetyZoneCreateDto dto)
        {
            var result = await _safetyZoneService.CreateAsync(dto);
            return Ok(result);
        }

        /// <summary>
        /// 获取老人的安全区域列表
        /// </summary>
        [HttpGet("elderly/{elderlyId}")]
        public async Task<IActionResult> GetByElderlyId(int elderlyId)
        {
            var result = await _safetyZoneService.GetByElderlyIdAsync(elderlyId);
            return Ok(result);
        }

        /// <summary>
        /// 启用/禁用安全区域
        /// </summary>
        [HttpPost("{id}/toggle")]
        [Authorize(Roles = "Admin,Family")]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var result = await _safetyZoneService.ToggleActiveAsync(id);
            return Ok(result);
        }

        /// <summary>
        /// 删除安全区域
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Family")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _safetyZoneService.DeleteAsync(id);
            return Ok(result);
        }
    }
}
