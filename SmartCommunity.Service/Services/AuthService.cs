using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SmartCommunity.Core.DTOs;
using SmartCommunity.Core.Entities;
using SmartCommunity.Core.Enums;
using SmartCommunity.Core.Interfaces;

namespace SmartCommunity.Service.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _uow;
        private readonly IConfiguration _config;

        public AuthService(IUnitOfWork uow, IConfiguration config)
        {
            _uow = uow;
            _config = config;
        }

        public async Task<ApiResponse<LoginResponse>> LoginAsync(LoginDto dto)
        {
            var user = await _uow.Users.GetByUsernameAsync(dto.Username);
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return ApiResponse<LoginResponse>.Fail("用户名或密码错误");

            if (!user.IsActive)
                return ApiResponse<LoginResponse>.Fail("账号已被禁用");

            var token = GenerateJwtToken(user);
            return ApiResponse<LoginResponse>.Success(new LoginResponse
            {
                Token = token,
                User = MapToDto(user)
            });
        }

        public async Task<ApiResponse<UserDto>> RegisterAsync(RegisterDto dto)
        {
            if (await _uow.Users.ExistsAsync(u => u.Username == dto.Username))
                return ApiResponse<UserDto>.Fail("用户名已存在");

            var user = new User
            {
                Username = dto.Username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                RealName = dto.RealName,
                Phone = dto.Phone,
                Email = dto.Email,
                Role = dto.Role,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            await _uow.Users.AddAsync(user);
            await _uow.SaveChangesAsync();

            // 注册老人角色时自动创建老人档案（含邀请码）
            if (dto.Role == UserRole.Elderly)
            {
                var profile = new ElderlyProfile
                {
                    UserId = user.Id,
                    IdCard = "",
                    Birthday = new DateTime(1950, 1, 1),
                    Gender = "男",
                    Address = "",
                    InviteCode = GenerateInviteCode(),
                    CreatedAt = DateTime.Now
                };
                await _uow.ElderlyProfiles.AddAsync(profile);
                await _uow.SaveChangesAsync();
            }

            return ApiResponse<UserDto>.Success(MapToDto(user), "注册成功");
        }

        private static string GenerateInviteCode()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            var random = Random.Shared;
            return new string(Enumerable.Range(0, 6).Select(_ => chars[random.Next(chars.Length)]).ToArray());
        }

        private string GenerateJwtToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, Enum.GetName(typeof(UserRole), user.Role)!),
                new Claim("RealName", user.RealName ?? "")
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddDays(7),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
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
