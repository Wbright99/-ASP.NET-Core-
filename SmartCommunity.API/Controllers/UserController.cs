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
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService) => _userService = userService;

        private int GetUserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        /// <summary>
        /// 获取当前用户信息
        /// </summary>
        [HttpGet("me")]
        public async Task<IActionResult> GetCurrentUser()
        {
            var result = await _userService.GetByIdAsync(GetUserId());
            return Ok(result);
        }

        /// <summary>
        /// 根据ID获取用户信息
        /// </summary>
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _userService.GetByIdAsync(id);
            return Ok(result);
        }

        /// <summary>
        /// 分页查询用户列表
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPaged([FromQuery] UserRole? role, [FromQuery] PageRequest request)
        {
            var result = await _userService.GetPagedAsync(role, request);
            return Ok(result);
        }

        /// <summary>
        /// 更新用户信息
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UserUpdateDto dto)
        {
            // 非管理员只能修改自己
            if (User.FindFirst(ClaimTypes.Role)?.Value != "Admin" && id != GetUserId())
                return Forbid();

            var result = await _userService.UpdateAsync(id, dto);
            return Ok(result);
        }

        /// <summary>
        /// 修改密码
        /// </summary>
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            var result = await _userService.ChangePasswordAsync(GetUserId(), dto);
            return Ok(result);
        }

        /// <summary>
        /// 启用/禁用用户
        /// </summary>
        [HttpPost("{id}/toggle")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var result = await _userService.ToggleActiveAsync(id);
            return Ok(result);
        }

        /// <summary>
        /// 管理员重置用户密码
        /// </summary>
        [HttpPost("{id}/reset-password")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ResetPassword(int id, [FromBody] ResetPasswordDto dto)
        {
            var result = await _userService.ResetPasswordAsync(id, dto.NewPassword);
            return Ok(result);
        }

        /// <summary>
        /// 管理员删除用户
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _userService.DeleteUserAsync(id);
            return Ok(result);
        }
    }
}
