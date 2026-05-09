using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCommunity.Core.DTOs;
using SmartCommunity.Core.Interfaces;

namespace SmartCommunity.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AlarmController : ControllerBase
    {
        private readonly IAlarmService _alarmService;

        public AlarmController(IAlarmService alarmService) => _alarmService = alarmService;

        private int GetUserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        /// <summary>
        /// 提交SOS/告警
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AlarmCreateDto dto)
        {
            var result = await _alarmService.CreateAsync(dto);
            return Ok(result);
        }

        /// <summary>
        /// 快捷SOS呼叫
        /// </summary>
        [HttpPost("sos")]
        public async Task<IActionResult> SOS([FromBody] SOSRequest? dto)
        {
            var userId = GetUserId();
            var user = User.FindFirst("RealName")?.Value ?? "未知用户";
            var alarm = new AlarmCreateDto
            {
                UserId = userId,
                AlarmType = Core.Enums.AlarmType.SOS,
                AlarmLevel = Core.Enums.AlarmLevel.Critical,
                Title = $"SOS紧急呼叫 - {user}",
                Content = dto?.Content ?? "老人发起紧急SOS呼叫",
                Location = dto?.Location,
                Longitude = dto?.Longitude,
                Latitude = dto?.Latitude
            };
            var result = await _alarmService.CreateAsync(alarm);
            return Ok(result);
        }

        /// <summary>
        /// 获取未处理告警列表
        /// </summary>
        [HttpGet("unhandled")]
        [Authorize(Roles = "Admin,Worker")]
        public async Task<IActionResult> GetUnHandled()
        {
            var result = await _alarmService.GetUnHandledAsync();
            return Ok(result);
        }

        /// <summary>
        /// 获取我的告警列表
        /// </summary>
        [HttpGet("my")]
        public async Task<IActionResult> GetMyAlarms()
        {
            var result = await _alarmService.GetByUserIdAsync(GetUserId());
            return Ok(result);
        }

        /// <summary>
        /// 处理告警
        /// </summary>
        [HttpPost("{id}/handle")]
        [Authorize(Roles = "Admin,Worker")]
        public async Task<IActionResult> Handle(int id, [FromBody] AlarmHandleDto dto)
        {
            var result = await _alarmService.HandleAsync(id, dto);
            return Ok(result);
        }

        /// <summary>
        /// 分页查询告警记录
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPaged([FromQuery] PageRequest request)
        {
            var result = await _alarmService.GetPagedAsync(request);
            return Ok(result);
        }
    }

    public class SOSRequest
    {
        public string? Content { get; set; }
        public string? Location { get; set; }
        public double? Longitude { get; set; }
        public double? Latitude { get; set; }
    }
}
