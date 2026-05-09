using Microsoft.EntityFrameworkCore;
using SmartCommunity.Core.DTOs;
using SmartCommunity.Core.Entities;
using SmartCommunity.Core.Enums;
using SmartCommunity.Core.Interfaces;

namespace SmartCommunity.Service.Services
{
    public class AlarmService : IAlarmService
    {
        private readonly IUnitOfWork _uow;

        public AlarmService(IUnitOfWork uow) => _uow = uow;

        public async Task<ApiResponse<AlarmDto>> CreateAsync(AlarmCreateDto dto)
        {
            var alarm = new Alarm
            {
                UserId = dto.UserId,
                AlarmType = dto.AlarmType,
                AlarmLevel = dto.AlarmLevel,
                Title = dto.Title,
                Content = dto.Content,
                Location = dto.Location,
                Longitude = dto.Longitude,
                Latitude = dto.Latitude,
                IsHandled = false,
                CreatedAt = DateTime.Now
            };

            await _uow.Alarms.AddAsync(alarm);
            await _uow.SaveChangesAsync();

            var result = await _uow.Alarms.Query().Include(a => a.User).FirstAsync(a => a.Id == alarm.Id);
            return ApiResponse<AlarmDto>.Success(MapToDto(result), "告警已提交");
        }

        public async Task<ApiResponse<List<AlarmDto>>> GetUnHandledAsync()
        {
            var alarms = await _uow.Alarms.GetUnHandledAsync();
            return ApiResponse<List<AlarmDto>>.Success(alarms.Select(MapToDto).ToList());
        }

        public async Task<ApiResponse<List<AlarmDto>>> GetByUserIdAsync(int userId)
        {
            var alarms = await _uow.Alarms.GetByUserIdAsync(userId);
            return ApiResponse<List<AlarmDto>>.Success(alarms.Select(MapToDto).ToList());
        }

        public async Task<ApiResponse<AlarmDto>> HandleAsync(int alarmId, AlarmHandleDto dto)
        {
            var alarm = await _uow.Alarms.Query().Include(a => a.User).FirstOrDefaultAsync(a => a.Id == alarmId);
            if (alarm == null) return ApiResponse<AlarmDto>.Fail("告警记录不存在");

            alarm.IsHandled = true;
            alarm.HandlerRemark = dto.HandlerRemark;
            alarm.HandledAt = DateTime.Now;

            _uow.Alarms.Update(alarm);
            await _uow.SaveChangesAsync();

            return ApiResponse<AlarmDto>.Success(MapToDto(alarm), "已处理");
        }

        public async Task<ApiResponse<PageResponse<AlarmDto>>> GetPagedAsync(PageRequest request)
        {
            var query = _uow.Alarms.Query().Include(a => a.User);

            var total = await query.CountAsync();
            var items = await query
                .OrderByDescending(a => a.CreatedAt)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(a => MapToDto(a))
                .ToListAsync();

            return ApiResponse<PageResponse<AlarmDto>>.Success(new PageResponse<AlarmDto>
            {
                Items = items,
                Total = total,
                Page = request.Page,
                PageSize = request.PageSize
            });
        }

        private static AlarmDto MapToDto(Alarm a) => new()
        {
            Id = a.Id,
            UserId = a.UserId,
            UserName = a.User?.RealName,
            AlarmType = a.AlarmType,
            AlarmLevel = a.AlarmLevel,
            Title = a.Title,
            Content = a.Content,
            Location = a.Location,
            Longitude = a.Longitude,
            Latitude = a.Latitude,
            IsHandled = a.IsHandled,
            HandlerRemark = a.HandlerRemark,
            HandledAt = a.HandledAt,
            CreatedAt = a.CreatedAt
        };
    }
}
