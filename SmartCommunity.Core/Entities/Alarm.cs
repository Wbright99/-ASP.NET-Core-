using SmartCommunity.Core.Enums;

namespace SmartCommunity.Core.Entities
{
    /// <summary>
    /// 告警记录表
    /// </summary>
    public class Alarm
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public AlarmType AlarmType { get; set; }
        public AlarmLevel AlarmLevel { get; set; }
        public string? Title { get; set; }
        public string? Content { get; set; }
        public string? Location { get; set; }
        public double? Longitude { get; set; }
        public double? Latitude { get; set; }
        public bool IsHandled { get; set; } = false;
        public string? HandlerRemark { get; set; }
        public DateTime? HandledAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // 导航属性
        public User User { get; set; } = null!;
    }
}
