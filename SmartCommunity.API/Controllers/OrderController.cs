using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCommunity.Core.DTOs;
using SmartCommunity.Core.Enums;
using SmartCommunity.Core.Interfaces;

namespace SmartCommunity.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService) => _orderService = orderService;

        private int GetUserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        /// <summary>
        /// 创建预约订单
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] OrderCreateDto dto)
        {
            var result = await _orderService.CreateAsync(GetUserId(), dto);
            return Ok(result);
        }

        /// <summary>
        /// 获取订单详情
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _orderService.GetByIdAsync(id);
            return Ok(result);
        }

        /// <summary>
        /// 分页查询订单列表
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPaged([FromQuery] OrderStatus? status, [FromQuery] PageRequest request)
        {
            var result = await _orderService.GetPagedAsync(status, request);
            return Ok(result);
        }

        /// <summary>
        /// 获取我的预约列表
        /// </summary>
        [HttpGet("my")]
        public async Task<IActionResult> GetMyOrders()
        {
            var result = await _orderService.GetByUserIdAsync(GetUserId());
            return Ok(result);
        }

        /// <summary>
        /// 获取我代预约的订单列表（家属）
        /// </summary>
        [HttpGet("booked-by-me")]
        public async Task<IActionResult> GetBookedByMe()
        {
            var result = await _orderService.GetByBookedByIdAsync(GetUserId());
            return Ok(result);
        }

        /// <summary>
        /// 获取绑定老人的所有订单（家属）
        /// </summary>
        [HttpGet("elderly")]
        public async Task<IActionResult> GetElderlyOrders()
        {
            var result = await _orderService.GetElderlyOrdersAsync(GetUserId());
            return Ok(result);
        }

        /// <summary>
        /// 获取可抢单列表（服务人员）
        /// </summary>
        [HttpGet("available")]
        [Authorize(Roles = "Worker")]
        public async Task<IActionResult> GetAvailable()
        {
            var result = await _orderService.GetAvailableAsync();
            return Ok(result);
        }

        /// <summary>
        /// 获取服务人员的工单列表
        /// </summary>
        [HttpGet("worker")]
        [Authorize(Roles = "Worker")]
        public async Task<IActionResult> GetWorkerOrders()
        {
            var result = await _orderService.GetByWorkerIdAsync(GetUserId());
            return Ok(result);
        }

        /// <summary>
        /// 管理员派单
        /// </summary>
        [HttpPost("{id}/assign")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Assign(int id, [FromBody] OrderAssignDto dto)
        {
            var result = await _orderService.AssignAsync(id, dto);
            return Ok(result);
        }

        /// <summary>
        /// 服务人员接单
        /// </summary>
        [HttpPost("{id}/accept")]
        [Authorize(Roles = "Worker")]
        public async Task<IActionResult> Accept(int id)
        {
            var result = await _orderService.AcceptAsync(id, GetUserId());
            return Ok(result);
        }

        /// <summary>
        /// 服务人员签到
        /// </summary>
        [HttpPost("{id}/check-in")]
        [Authorize(Roles = "Worker")]
        public async Task<IActionResult> CheckIn(int id)
        {
            var result = await _orderService.CheckInAsync(id, GetUserId());
            return Ok(result);
        }

        /// <summary>
        /// 服务人员签出
        /// </summary>
        [HttpPost("{id}/check-out")]
        [Authorize(Roles = "Worker")]
        public async Task<IActionResult> CheckOut(int id)
        {
            var result = await _orderService.CheckOutAsync(id, GetUserId());
            return Ok(result);
        }

        /// <summary>
        /// 完成服务
        /// </summary>
        [HttpPost("{id}/complete")]
        [Authorize(Roles = "Worker")]
        public async Task<IActionResult> Complete(int id, [FromBody] OrderCompleteDto dto)
        {
            var result = await _orderService.CompleteAsync(id, GetUserId(), dto);
            return Ok(result);
        }

        /// <summary>
        /// 取消订单
        /// </summary>
        [HttpPost("{id}/cancel")]
        public async Task<IActionResult> Cancel(int id)
        {
            var result = await _orderService.CancelAsync(id, GetUserId());
            return Ok(result);
        }

        /// <summary>
        /// 评价订单
        /// </summary>
        [HttpPost("{id}/rate")]
        public async Task<IActionResult> Rate(int id, [FromBody] OrderRateDto dto)
        {
            var result = await _orderService.RateAsync(id, GetUserId(), dto);
            return Ok(result);
        }

        /// <summary>
        /// 支付订单
        /// </summary>
        [HttpPost("{id}/pay")]
        public async Task<IActionResult> Pay(int id)
        {
            var result = await _orderService.PayAsync(id, GetUserId());
            return Ok(result);
        }
    }
}
