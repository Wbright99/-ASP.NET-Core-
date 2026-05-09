using SmartCommunity.Core.Enums;

namespace SmartCommunity.Core.DTOs
{
    public class HealthDataDto
    {
        public int Id { get; set; }
        public int ElderlyId { get; set; }
        public decimal? HeartRate { get; set; }
        public decimal? BloodPressureHigh { get; set; }
        public decimal? BloodPressureLow { get; set; }
        public decimal? BloodSugar { get; set; }
        public decimal? BodyTemperature { get; set; }
        public decimal? BloodOxygen { get; set; }
        public decimal? Weight { get; set; }
        public string? DeviceId { get; set; }
        public DateTime RecordTime { get; set; }
    }

    public class HealthDataCreateDto
    {
        public int ElderlyId { get; set; }
        public decimal? HeartRate { get; set; }
        public decimal? BloodPressureHigh { get; set; }
        public decimal? BloodPressureLow { get; set; }
        public decimal? BloodSugar { get; set; }
        public decimal? BodyTemperature { get; set; }
        public decimal? BloodOxygen { get; set; }
        public decimal? Weight { get; set; }
        public string? DeviceId { get; set; }
        public DateTime? RecordTime { get; set; }
    }

    public class HealthStatsDto
    {
        public string Date { get; set; } = string.Empty;
        public decimal? AvgHeartRate { get; set; }
        public decimal? AvgBloodPressureHigh { get; set; }
        public decimal? AvgBloodPressureLow { get; set; }
        public decimal? AvgBloodSugar { get; set; }
    }

    public class AlarmDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public AlarmType AlarmType { get; set; }
        public AlarmLevel AlarmLevel { get; set; }
        public string? Title { get; set; }
        public string? Content { get; set; }
        public string? Location { get; set; }
        public double? Longitude { get; set; }
        public double? Latitude { get; set; }
        public bool IsHandled { get; set; }
        public string? HandlerRemark { get; set; }
        public DateTime? HandledAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class AlarmCreateDto
    {
        public int UserId { get; set; }
        public AlarmType AlarmType { get; set; }
        public AlarmLevel AlarmLevel { get; set; } = AlarmLevel.Critical;
        public string? Title { get; set; }
        public string? Content { get; set; }
        public string? Location { get; set; }
        public double? Longitude { get; set; }
        public double? Latitude { get; set; }
    }

    public class AlarmHandleDto
    {
        public string? HandlerRemark { get; set; }
    }

    public class SafetyZoneDto
    {
        public int Id { get; set; }
        public int ElderlyId { get; set; }
        public string Name { get; set; } = string.Empty;
        public double CenterLng { get; set; }
        public double CenterLat { get; set; }
        public double Radius { get; set; }
        public bool IsActive { get; set; }
    }

    public class SafetyZoneCreateDto
    {
        public int ElderlyId { get; set; }
        public string Name { get; set; } = string.Empty;
        public double CenterLng { get; set; }
        public double CenterLat { get; set; }
        public double Radius { get; set; }
    }
}
