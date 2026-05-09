namespace SmartCommunity.Core.Entities
{
    /// <summary>
    /// 安全区域表
    /// </summary>
    public class SafetyZone
    {
        public int Id { get; set; }
        public int ElderlyId { get; set; }
        public string Name { get; set; } = string.Empty;
        public double CenterLng { get; set; }
        public double CenterLat { get; set; }
        public double Radius { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // 导航属性
        public ElderlyProfile Elderly { get; set; } = null!;
    }
}
