using Microsoft.EntityFrameworkCore;
using SmartCommunity.Core.DTOs;
using SmartCommunity.Core.Entities;
using SmartCommunity.Core.Enums;
using SmartCommunity.Core.Interfaces;

namespace SmartCommunity.Service.Services
{
    public class HealthService : IHealthService
    {
        private readonly IUnitOfWork _uow;

        public HealthService(IUnitOfWork uow) => _uow = uow;

        public async Task<ApiResponse<HealthDataDto>> UploadAsync(HealthDataCreateDto dto)
        {
            var data = new HealthData
            {
                ElderlyId = dto.ElderlyId,
                HeartRate = dto.HeartRate,
                BloodPressureHigh = dto.BloodPressureHigh,
                BloodPressureLow = dto.BloodPressureLow,
                BloodSugar = dto.BloodSugar,
                BodyTemperature = dto.BodyTemperature,
                BloodOxygen = dto.BloodOxygen,
                Weight = dto.Weight,
                DeviceId = dto.DeviceId,
                RecordTime = dto.RecordTime ?? DateTime.Now,
                CreatedAt = DateTime.Now
            };

            await _uow.HealthData.AddAsync(data);

            // 健康异常检测（在同一事务中保存）
            await CheckHealthAbnormal(data);

            await _uow.SaveChangesAsync();

            return ApiResponse<HealthDataDto>.Success(MapToDto(data), "上传成功");
        }

        public async Task<ApiResponse<List<HealthDataDto>>> GetByElderlyIdAsync(int elderlyId, DateTime? start, DateTime? end)
        {
            var list = await _uow.HealthData.GetByElderlyIdAsync(elderlyId, start, end);
            return ApiResponse<List<HealthDataDto>>.Success(list.Select(MapToDto).ToList());
        }

        public async Task<ApiResponse<List<HealthStatsDto>>> GetStatsAsync(int elderlyId, int days)
        {
            var stats = await _uow.HealthData.GetHealthStatsAsync(elderlyId, days);
            return ApiResponse<List<HealthStatsDto>>.Success(stats);
        }

        public async Task<ApiResponse<HealthDataDto>> GetLatestAsync(int elderlyId)
        {
            var data = await _uow.HealthData.Query()
                .Where(h => h.ElderlyId == elderlyId)
                .OrderByDescending(h => h.RecordTime)
                .FirstOrDefaultAsync();

            if (data == null) return ApiResponse<HealthDataDto>.Fail("暂无健康数据");
            return ApiResponse<HealthDataDto>.Success(MapToDto(data));
        }

        private async Task CheckHealthAbnormal(HealthData data)
        {
            var reasons = new List<string>();

            // 心率检测
            if (data.HeartRate is < 50 or > 120)
                reasons.Add($"心率异常({data.HeartRate})");

            // 收缩压检测
            if (data.BloodPressureHigh is > 140)
                reasons.Add($"收缩压偏高({data.BloodPressureHigh})");
            if (data.BloodPressureHigh is < 90)
                reasons.Add($"收缩压偏低({data.BloodPressureHigh})");

            // 舒张压检测
            if (data.BloodPressureLow is > 90)
                reasons.Add($"舒张压偏高({data.BloodPressureLow})");
            if (data.BloodPressureLow is < 60)
                reasons.Add($"舒张压偏低({data.BloodPressureLow})");

            // 血糖检测
            if (data.BloodSugar is > 11.1m)
                reasons.Add($"血糖偏高({data.BloodSugar})");
            if (data.BloodSugar is < 3.9m)
                reasons.Add($"血糖偏低({data.BloodSugar})");

            // 血氧检测
            if (data.BloodOxygen is < 95)
                reasons.Add($"血氧偏低({data.BloodOxygen})");

            // 体温检测
            if (data.BodyTemperature is > 37.5m)
                reasons.Add($"体温偏高({data.BodyTemperature})");

            if (reasons.Count > 0)
            {
                var elderlyProfile = await _uow.ElderlyProfiles.GetByIdAsync(data.ElderlyId);
                if (elderlyProfile != null)
                {
                    var alarm = new Alarm
                    {
                        UserId = elderlyProfile.UserId,
                        AlarmType = AlarmType.HealthAbnormal,
                        AlarmLevel = reasons.Any(r => r.Contains("偏高") || r.Contains("偏低")) ? AlarmLevel.Warning : AlarmLevel.Info,
                        Title = "健康数据异常",
                        Content = string.Join("; ", reasons),
                        CreatedAt = DateTime.Now
                    };
                    await _uow.Alarms.AddAsync(alarm);
                }
            }
        }

        private static HealthDataDto MapToDto(HealthData h) => new()
        {
            Id = h.Id,
            ElderlyId = h.ElderlyId,
            HeartRate = h.HeartRate,
            BloodPressureHigh = h.BloodPressureHigh,
            BloodPressureLow = h.BloodPressureLow,
            BloodSugar = h.BloodSugar,
            BodyTemperature = h.BodyTemperature,
            BloodOxygen = h.BloodOxygen,
            Weight = h.Weight,
            DeviceId = h.DeviceId,
            RecordTime = h.RecordTime
        };
    }
}
