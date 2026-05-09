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
    public class ElderlyController : ControllerBase
    {
        private readonly IElderlyService _elderlyService;

        public ElderlyController(IElderlyService elderlyService) => _elderlyService = elderlyService;

        private int GetUserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        /// <summary>
        /// 根据ID获取老人档案
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _elderlyService.GetByIdAsync(id);
            return Ok(result);
        }

        /// <summary>
        /// 根据用户ID获取老人档案
        /// </summary>
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUserId(int userId)
        {
            var result = await _elderlyService.GetByUserIdAsync(userId);
            return Ok(result);
        }

        /// <summary>
        /// 获取所有老人档案
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _elderlyService.GetAllAsync();
            return Ok(result);
        }

        /// <summary>
        /// 创建老人档案
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Family")]
        public async Task<IActionResult> Create([FromBody] ElderlyProfileCreateDto dto)
        {
            var result = await _elderlyService.CreateAsync(dto);
            return Ok(result);
        }

        /// <summary>
        /// 更新老人档案
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ElderlyProfileCreateDto dto)
        {
            var result = await _elderlyService.UpdateAsync(id, dto);
            return Ok(result);
        }

        /// <summary>
        /// 绑定家属关系
        /// </summary>
        [HttpPost("family-relation")]
        [Authorize(Roles = "Admin,Family")]
        public async Task<IActionResult> AddFamilyRelation([FromBody] FamilyRelationCreateDto dto)
        {
            var result = await _elderlyService.AddFamilyRelationAsync(dto);
            return Ok(result);
        }

        /// <summary>
        /// 获取老人的家属列表
        /// </summary>
        [HttpGet("{elderlyUserId}/family")]
        public async Task<IActionResult> GetFamilyRelations(int elderlyUserId)
        {
            var result = await _elderlyService.GetFamilyRelationsAsync(elderlyUserId);
            return Ok(result);
        }

        /// <summary>
        /// 获取家属绑定的老人列表
        /// </summary>
        [HttpGet("family/{familyUserId}")]
        public async Task<IActionResult> GetElderlyByFamily(int familyUserId)
        {
            var result = await _elderlyService.GetElderlyByFamilyAsync(familyUserId);
            return Ok(result);
        }

        /// <summary>
        /// 生成/刷新邀请码
        /// </summary>
        [HttpPost("invite-code/{elderlyUserId}")]
        public async Task<IActionResult> GenerateInviteCode(int elderlyUserId)
        {
            var result = await _elderlyService.GenerateInviteCodeAsync(elderlyUserId);
            return Ok(result);
        }

        /// <summary>
        /// 通过邀请码绑定老人
        /// </summary>
        [HttpPost("bind-by-code")]
        [Authorize(Roles = "Family,Admin")]
        public async Task<IActionResult> BindByInviteCode([FromBody] BindByInviteCodeDto dto)
        {
            var result = await _elderlyService.BindByInviteCodeAsync(GetUserId(), dto.InviteCode);
            return Ok(result);
        }
    }
}
