namespace SmartCommunity.Core.Entities
{
    /// <summary>
    /// 服务项目表
    /// </summary>
    public class ServiceItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Category { get; set; }
        public decimal Price { get; set; }
        public string? Icon { get; set; }
        public string? ImageUrl { get; set; }
        public int Duration { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // 导航属性
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
