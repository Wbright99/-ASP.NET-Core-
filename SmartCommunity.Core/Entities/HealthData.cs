namespace SmartCommunity.Core.Entities
{
    /// <summary>
    /// 健康数据表
    /// </summary>
    public class HealthData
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
        public string? Source { get; set; }
        public DateTime RecordTime { get; set; } = DateTime.Now;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // 导航属性
        public ElderlyProfile Elderly { get; set; } = null!;
    }
}
