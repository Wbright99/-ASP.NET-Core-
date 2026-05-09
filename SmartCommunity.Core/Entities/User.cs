using SmartCommunity.Core.Enums;

namespace SmartCommunity.Core.Entities
{
    /// <summary>
    /// 用户表（老人/家属/社区人员/管理员）
    /// </summary>
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string RealName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Avatar { get; set; }
        public UserRole Role { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        // 导航属性
        public ElderlyProfile? ElderlyProfile { get; set; }
        public ICollection<FamilyRelation> AsElderlyRelations { get; set; } = new List<FamilyRelation>();
        public ICollection<FamilyRelation> AsFamilyRelations { get; set; } = new List<FamilyRelation>();
        public ICollection<Order> CreatedOrders { get; set; } = new List<Order>();
        public ICollection<Order> WorkerOrders { get; set; } = new List<Order>();
        public ICollection<Alarm> Alarms { get; set; } = new List<Alarm>();
    }
}
