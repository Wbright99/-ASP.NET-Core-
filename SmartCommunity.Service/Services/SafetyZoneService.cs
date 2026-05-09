using SmartCommunity.Core.DTOs;
using SmartCommunity.Core.Entities;
using SmartCommunity.Core.Interfaces;

namespace SmartCommunity.Service.Services
{
    public class SafetyZoneService : ISafetyZoneService
    {
        private readonly IUnitOfWork _uow;

        public SafetyZoneService(IUnitOfWork uow) => _uow = uow;

        public async Task<ApiResponse<SafetyZoneDto>> CreateAsync(SafetyZoneCreateDto dto)
        {
            var zone = new SafetyZone
            {
                ElderlyId = dto.ElderlyId,
                Name = dto.Name,
                CenterLng = dto.CenterLng,
                CenterLat = dto.CenterLat,
                Radius = dto.Radius,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            await _uow.SafetyZones.AddAsync(zone);
            await _uow.SaveChangesAsync();

            return ApiResponse<SafetyZoneDto>.Success(MapToDto(zone), "创建成功");
        }

        public async Task<ApiResponse<List<SafetyZoneDto>>> GetByElderlyIdAsync(int elderlyId)
        {
            var zones = await _uow.SafetyZones.FindAsync(z => z.ElderlyId == elderlyId);
            return ApiResponse<List<SafetyZoneDto>>.Success(zones.Select(MapToDto).ToList());
        }

        public async Task<ApiResponse<object>> ToggleActiveAsync(int id)
        {
            var zone = await _uow.SafetyZones.GetByIdAsync(id);
            if (zone == null) return ApiResponse<object>.Fail("安全区域不存在");

            zone.IsActive = !zone.IsActive;
            _uow.SafetyZones.Update(zone);
            await _uow.SaveChangesAsync();

            return ApiResponse<object>.Ok(zone.IsActive ? "已启用" : "已禁用");
        }

        public async Task<ApiResponse<object>> DeleteAsync(int id)
        {
            var zone = await _uow.SafetyZones.GetByIdAsync(id);
            if (zone == null) return ApiResponse<object>.Fail("安全区域不存在");

            _uow.SafetyZones.Remove(zone);
            await _uow.SaveChangesAsync();

            return ApiResponse<object>.Ok("已删除");
        }

        private static SafetyZoneDto MapToDto(SafetyZone z) => new()
        {
            Id = z.Id,
            ElderlyId = z.ElderlyId,
            Name = z.Name,
            CenterLng = z.CenterLng,
            CenterLat = z.CenterLat,
            Radius = z.Radius,
            IsActive = z.IsActive
        };
    }
}
