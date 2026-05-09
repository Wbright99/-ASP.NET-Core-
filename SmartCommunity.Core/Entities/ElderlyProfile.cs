namespace SmartCommunity.Core.Entities
{
    /// <summary>
    /// 老人信息表
    /// </summary>
    public class ElderlyProfile
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string IdCard { get; set; } = string.Empty;
        public DateTime Birthday { get; set; }
        public string Gender { get; set; } = "男";
        public string Address { get; set; } = string.Empty;
        public string? MedicalHistory { get; set; }
        public string? AllergyInfo { get; set; }
        public string? EmergencyContact { get; set; }
        public string? EmergencyPhone { get; set; }
        public string? Photo { get; set; }
        public string? InviteCode { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // 导航属性
        public User User { get; set; } = null!;
        public ICollection<HealthData> HealthData { get; set; } = new List<HealthData>();
        public ICollection<SafetyZone> SafetyZones { get; set; } = new List<SafetyZone>();
    }
}
