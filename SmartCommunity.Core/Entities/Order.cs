using SmartCommunity.Core.Enums;

namespace SmartCommunity.Core.Entities
{
    /// <summary>
    /// 订单/工单表
    /// </summary>
    public class Order
    {
        public int Id { get; set; }
        public string OrderNo { get; set; } = string.Empty;
        public int ServiceItemId { get; set; }
        public int UserId { get; set; }
        public int? WorkerId { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public PayStatus PayStatus { get; set; } = PayStatus.Unpaid;
        public decimal Amount { get; set; }
        public DateTime? ServiceTime { get; set; }
        public string? ServiceAddress { get; set; }
        public string? Remark { get; set; }
        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public string? ServiceRecord { get; set; }
        public int? Rating { get; set; }
        public string? RatingContent { get; set; }
        public int? BookedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        // 导航属性
        public ServiceItem ServiceItem { get; set; } = null!;
        public User User { get; set; } = null!;
        public User? Worker { get; set; }
    }
}
