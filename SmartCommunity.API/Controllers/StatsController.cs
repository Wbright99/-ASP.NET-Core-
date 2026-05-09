using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCommunity.Core.Interfaces;

namespace SmartCommunity.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class StatsController : ControllerBase
    {
        private readonly IStatsService _statsService;

        public StatsController(IStatsService statsService) => _statsService = statsService;

        /// <summary>
        /// 获取数据看板
        /// </summary>
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            var result = await _statsService.GetDashboardAsync();
            return Ok(result);
        }

        /// <summary>
        /// 获取订单统计数据
        /// </summary>
        [HttpGet("orders")]
        public async Task<IActionResult> GetOrderStats([FromQuery] int days = 30)
        {
            var result = await _statsService.GetOrderStatsAsync(days);
            return Ok(result);
        }

        /// <summary>
        /// 获取服务人员收入统计
        /// </summary>
        [HttpGet("worker-income")]
        public async Task<IActionResult> GetWorkerIncome()
        {
            var result = await _statsService.GetWorkerIncomeAsync();
            return Ok(result);
        }
    }

    /// <summary>
    /// 服务人员工作记录
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Worker")]
    public class WorkRecordController : ControllerBase
    {
        private readonly IStatsService _statsService;

        public WorkRecordController(IStatsService statsService) => _statsService = statsService;

        /// <summary>
        /// 获取我的工作记录
        /// </summary>
        [HttpGet("my")]
        public async Task<IActionResult> GetMyRecords()
        {
            var workerId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var result = await _statsService.GetWorkerRecordsAsync(workerId);
            return Ok(result);
        }
    }
}
