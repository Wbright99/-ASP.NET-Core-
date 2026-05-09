namespace SmartCommunity.Core.Entities
{
    /// <summary>
    /// 家属-老人关联表
    /// </summary>
    public class FamilyRelation
    {
        public int Id { get; set; }
        public int FamilyUserId { get; set; }
        public int ElderlyUserId { get; set; }
        public string Relation { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // 导航属性
        public User FamilyUser { get; set; } = null!;
        public User ElderlyUser { get; set; } = null!;
    }
}
