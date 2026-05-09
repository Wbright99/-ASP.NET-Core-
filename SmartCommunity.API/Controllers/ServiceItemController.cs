using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCommunity.Core.DTOs;
using SmartCommunity.Core.Interfaces;

namespace SmartCommunity.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServiceItemController : ControllerBase
    {
        private readonly IServiceItemService _service;

        public ServiceItemController(IServiceItemService service) => _service = service;

        /// <summary>
        /// 分页查询服务项目列表
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetPaged([FromQuery] string? category, [FromQuery] PageRequest request)
        {
            var result = await _service.GetPagedAsync(category, request);
            return Ok(result);
        }

        /// <summary>
        /// 获取服务项目详情
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            return Ok(result);
        }

        /// <summary>
        /// 创建服务项目
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] ServiceItemCreateDto dto)
        {
            var result = await _service.CreateAsync(dto);
            return Ok(result);
        }

        /// <summary>
        /// 更新服务项目
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] ServiceItemCreateDto dto)
        {
            var result = await _service.UpdateAsync(id, dto);
            return Ok(result);
        }

        /// <summary>
        /// 上架/下架服务项目
        /// </summary>
        [HttpPost("{id}/toggle")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var result = await _service.ToggleActiveAsync(id);
            return Ok(result);
        }
    }
}
