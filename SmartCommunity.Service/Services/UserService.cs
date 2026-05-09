using Microsoft.EntityFrameworkCore;
using SmartCommunity.Core.DTOs;
using SmartCommunity.Core.Entities;
using SmartCommunity.Core.Enums;
using SmartCommunity.Core.Interfaces;

namespace SmartCommunity.Service.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _uow;

        public UserService(IUnitOfWork uow) => _uow = uow;

        public async Task<ApiResponse<UserDto>> GetByIdAsync(int id)
        {
            var user = await _uow.Users.GetByIdAsync(id);
            if (user == null) return ApiResponse<UserDto>.Fail("用户不存在");
            return ApiResponse<UserDto>.Success(MapToDto(user));
        }

        public async Task<ApiResponse<PageResponse<UserDto>>> GetPagedAsync(UserRole? role, PageRequest request)
        {
            var query = _uow.Users.Query();
            if (role.HasValue) query = query.Where(u => u.Role == role.Value);

            var total = await query.CountAsync();
            var items = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(u => MapToDto(u))
                .ToListAsync();

            return ApiResponse<PageResponse<UserDto>>.Success(new PageResponse<UserDto>
            {
                Items = items,
                Total = total,
                Page = request.Page,
                PageSize = request.PageSize
            });
        }

        public async Task<ApiResponse<UserDto>> UpdateAsync(int id, UserUpdateDto dto)
        {
            var user = await _uow.Users.GetByIdAsync(id);
            if (user == null) return ApiResponse<UserDto>.Fail("用户不存在");

            if (dto.RealName != null) user.RealName = dto.RealName;
            if (dto.Phone != null) user.Phone = dto.Phone;
            if (dto.Email != null) user.Email = dto.Email;
            if (dto.Avatar != null) user.Avatar = dto.Avatar;
            user.UpdatedAt = DateTime.Now;

            _uow.Users.Update(user);
            await _uow.SaveChangesAsync();

            return ApiResponse<UserDto>.Success(MapToDto(user), "更新成功");
        }

        public async Task<ApiResponse<object>> ChangePasswordAsync(int id, ChangePasswordDto dto)
        {
            var user = await _uow.Users.GetByIdAsync(id);
            if (user == null) return ApiResponse<object>.Fail("用户不存在");

            if (!BCrypt.Net.BCrypt.Verify(dto.OldPassword, user.PasswordHash))
                return ApiResponse<object>.Fail("原密码错误");

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            user.UpdatedAt = DateTime.Now;

            _uow.Users.Update(user);
            await _uow.SaveChangesAsync();

            return ApiResponse<object>.Ok("密码修改成功");
        }

        public async Task<ApiResponse<object>> ToggleActiveAsync(int id)
        {
            var user = await _uow.Users.GetByIdAsync(id);
            if (user == null) return ApiResponse<object>.Fail("用户不存在");

            user.IsActive = !user.IsActive;
            user.UpdatedAt = DateTime.Now;

            _uow.Users.Update(user);
            await _uow.SaveChangesAsync();

            return ApiResponse<object>.Ok(user.IsActive ? "已启用" : "已禁用");
        }

        public async Task<ApiResponse<object>> ResetPasswordAsync(int id, string newPassword)
        {
            var user = await _uow.Users.GetByIdAsync(id);
            if (user == null) return ApiResponse<object>.Fail("用户不存在");

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            user.UpdatedAt = DateTime.Now;

            _uow.Users.Update(user);
            await _uow.SaveChangesAsync();

            return ApiResponse<object>.Ok("密码已重置");
        }

        public async Task<ApiResponse<object>> DeleteUserAsync(int id)
        {
            var user = await _uow.Users.GetByIdAsync(id);
            if (user == null) return ApiResponse<object>.Fail("用户不存在");

            _uow.Users.Remove(user);
            await _uow.SaveChangesAsync();

            return ApiResponse<object>.Ok("用户已删除");
        }

        private static UserDto MapToDto(User user) => new()
        {
            Id = user.Id,
            Username = user.Username,
            RealName = user.RealName,
            Phone = user.Phone,
            Email = user.Email,
            Avatar = user.Avatar,
            Role = user.Role,
            IsActive = user.IsActive
        };
    }
}
